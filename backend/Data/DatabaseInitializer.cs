using System.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using BCrypt.Net;
using Dapper;

namespace NoteApplication.Api.Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;
    private readonly bool _shouldSeedData;
    private readonly ILogger<DatabaseInitializer>? _logger;

    public DatabaseInitializer(IConfiguration configuration, IWebHostEnvironment? environment = null, ILogger<DatabaseInitializer>? logger = null)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection string not found");
        // Only seed data in Development environment
        _shouldSeedData = environment?.IsDevelopment() ?? false;
        _logger = logger;

        _logger?.LogInformation($"DatabaseInitializer: Environment = {environment?.EnvironmentName}, ShouldSeedData = {_shouldSeedData}");
    }

    public void Initialize()
    {
        // First, connect to master database to create the application database if it doesn't exist
        var masterConnectionString = _connectionString.Replace("Database=NoteApplicationDb;", "Database=master;");
        using (var masterConnection = new SqlConnection(masterConnectionString))
        {
            masterConnection.Open();

            // Create database if it doesn't exist
            var createDbCommand = new SqlCommand(@"
                IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'NoteApplicationDb')
                BEGIN
                    CREATE DATABASE NoteApplicationDb;
                END
            ", masterConnection);
            createDbCommand.ExecuteNonQuery();
        }

        // Now connect to the application database
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        // Create Users table
        var createUsersTable = @"
            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
            BEGIN
                CREATE TABLE [dbo].[Users] (
                    Id NVARCHAR(450) PRIMARY KEY,
                    Email NVARCHAR(255) NOT NULL UNIQUE,
                    Name NVARCHAR(255) NOT NULL,
                    PasswordHash NVARCHAR(MAX) NOT NULL,
                    ProfileImageUrl NVARCHAR(MAX),
                    CreatedAt NVARCHAR(50) NOT NULL,
                    UpdatedAt NVARCHAR(50) NOT NULL
                );
            END

            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Email' AND object_id = OBJECT_ID(N'[dbo].[Users]'))
            BEGIN
                CREATE INDEX IX_Users_Email ON [dbo].[Users](Email);
            END
        ";

        // Create Folders table
        var createFoldersTable = @"
            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Folders]') AND type in (N'U'))
            BEGIN
                CREATE TABLE [dbo].[Folders] (
                    Id NVARCHAR(450) PRIMARY KEY,
                    Name NVARCHAR(255) NOT NULL,
                    UserId NVARCHAR(450) NOT NULL,
                    CreatedAt NVARCHAR(50) NOT NULL,
                    UpdatedAt NVARCHAR(50) NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES [dbo].[Users](Id) ON DELETE CASCADE
                );
            END

            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Folders_UserId' AND object_id = OBJECT_ID(N'[dbo].[Folders]'))
            BEGIN
                CREATE INDEX IX_Folders_UserId ON [dbo].[Folders](UserId);
            END
        ";

        // Create Notes table
        var createNotesTable = @"
            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Notes]') AND type in (N'U'))
            BEGIN
                CREATE TABLE [dbo].[Notes] (
                    Id NVARCHAR(450) PRIMARY KEY,
                    Title NVARCHAR(255) NOT NULL,
                    Description NVARCHAR(MAX),
                    Content NVARCHAR(MAX) NOT NULL,
                    UserId NVARCHAR(450) NOT NULL,
                    FolderId NVARCHAR(450),
                    Deleted BIT NOT NULL DEFAULT 0,
                    DeletedAt NVARCHAR(50),
                    CreatedAt NVARCHAR(50) NOT NULL,
                    UpdatedAt NVARCHAR(50) NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES [dbo].[Users](Id) ON DELETE CASCADE,
                    FOREIGN KEY (FolderId) REFERENCES [dbo].[Folders](Id) ON DELETE NO ACTION
                );
            END

            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Notes_UserId' AND object_id = OBJECT_ID(N'[dbo].[Notes]'))
            BEGIN
                CREATE INDEX IX_Notes_UserId ON [dbo].[Notes](UserId);
            END

            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Notes_FolderId' AND object_id = OBJECT_ID(N'[dbo].[Notes]'))
            BEGIN
                CREATE INDEX IX_Notes_FolderId ON [dbo].[Notes](FolderId);
            END

            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Notes_Deleted' AND object_id = OBJECT_ID(N'[dbo].[Notes]'))
            BEGIN
                CREATE INDEX IX_Notes_Deleted ON [dbo].[Notes](Deleted);
            END
        ";

        using var command = connection.CreateCommand();
        command.CommandText = createUsersTable + createFoldersTable + createNotesTable;
        command.ExecuteNonQuery();

        _logger?.LogInformation("Database tables initialized successfully");

        // Seed sample data only in Development environment
        if (_shouldSeedData)
        {
            _logger?.LogInformation("Starting to seed sample data...");
            SeedData(connection);
            _logger?.LogInformation("Seed data process completed");
        }
        else
        {
            _logger?.LogWarning("Seed data skipped - not in Development environment");
        }
    }

    private void SeedData(SqlConnection connection)
    {
        // Check if test seed users already exist
        var testUserCount = connection.QueryFirstOrDefault<int>(
            "SELECT COUNT(*) FROM [dbo].[Users] WHERE Email IN ('john.doe@example.com', 'jane.smith@example.com')");
        _logger?.LogInformation($"Test seed users count: {testUserCount}");

        // If users exist, check if they have notes (to determine if full seed was done)
        if (testUserCount >= 2)
        {
            var user1 = connection.QueryFirstOrDefault<string>(
                "SELECT Id FROM [dbo].[Users] WHERE Email = 'john.doe@example.com'");
            var user2 = connection.QueryFirstOrDefault<string>(
                "SELECT Id FROM [dbo].[Users] WHERE Email = 'jane.smith@example.com'");

            if (!string.IsNullOrEmpty(user1) && !string.IsNullOrEmpty(user2))
            {
                var notesCount = connection.QueryFirstOrDefault<int>(
                    "SELECT COUNT(*) FROM [dbo].[Notes] WHERE UserId IN (@UserId1, @UserId2)",
                    new { UserId1 = user1, UserId2 = user2 });

                _logger?.LogInformation($"Existing test users found with {notesCount} notes");

                if (notesCount >= 5) // We seed 5 notes
                {
                    _logger?.LogInformation("Seed data skipped - complete test data already exists in database");
                    return; // Complete test data already seeded
                }

                _logger?.LogInformation("Test users exist but notes are missing. Will skip user creation but will add missing folders and notes.");
                // Users exist, but we need to seed folders and notes
                SeedFoldersAndNotes(connection, user1, user2);
                return;
            }
        }

        _logger?.LogInformation("Test seed users not found, proceeding with full seed data...");

        var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // Seed Users
        var userId1 = Guid.NewGuid().ToString();
        var userId2 = Guid.NewGuid().ToString();

        var passwordHash1 = BCrypt.Net.BCrypt.HashPassword("password123");
        var passwordHash2 = BCrypt.Net.BCrypt.HashPassword("test123");

        try
        {
            connection.Execute(@"
                INSERT INTO [dbo].[Users] (Id, Email, Name, PasswordHash, ProfileImageUrl, CreatedAt, UpdatedAt)
                VALUES 
                    (@Id1, @Email1, @Name1, @PasswordHash1, NULL, @CreatedAt, @UpdatedAt),
                    (@Id2, @Email2, @Name2, @PasswordHash2, NULL, @CreatedAt, @UpdatedAt)
            ", new
            {
                Id1 = userId1,
                Email1 = "john.doe@example.com",
                Name1 = "John Doe",
                PasswordHash1 = passwordHash1,
                Id2 = userId2,
                Email2 = "jane.smith@example.com",
                Name2 = "Jane Smith",
                PasswordHash2 = passwordHash2,
                CreatedAt = now,
                UpdatedAt = now
            });
            _logger?.LogInformation($"Successfully seeded 2 users: {userId1}, {userId2}");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error seeding users");
            throw;
        }

        // Seed Folders and Notes with the user IDs
        SeedFoldersAndNotes(connection, userId1, userId2);
    }

    private void SeedFoldersAndNotes(SqlConnection connection, string userId1, string userId2)
    {
        var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // Check if folders already exist for these users
        var existingFolders = connection.Query<dynamic>(
            "SELECT Id, Name, UserId FROM [dbo].[Folders] WHERE UserId IN (@UserId1, @UserId2)",
            new { UserId1 = userId1, UserId2 = userId2 }).ToList();

        string folderId1, folderId2, folderId3;

        // Find or create Work folder for userId1
        var workFolder = existingFolders.FirstOrDefault(f => f.UserId == userId1 && f.Name == "Work");
        folderId1 = workFolder != null ? workFolder.Id : Guid.NewGuid().ToString();

        // Find or create Personal folder for userId1
        var personalFolder = existingFolders.FirstOrDefault(f => f.UserId == userId1 && f.Name == "Personal");
        folderId2 = personalFolder != null ? personalFolder.Id : Guid.NewGuid().ToString();

        // Find or create Projects folder for userId2
        var projectsFolder = existingFolders.FirstOrDefault(f => f.UserId == userId2 && f.Name == "Projects");
        folderId3 = projectsFolder != null ? projectsFolder.Id : Guid.NewGuid().ToString();

        // Seed Folders (only if they don't exist)
        try
        {
            if (workFolder == null)
            {
                connection.Execute(@"
                    INSERT INTO [dbo].[Folders] (Id, Name, UserId, CreatedAt, UpdatedAt)
                    VALUES (@Id, @Name, @UserId, @CreatedAt, @UpdatedAt)
                ", new { Id = folderId1, Name = "Work", UserId = userId1, CreatedAt = now, UpdatedAt = now });
                _logger?.LogInformation($"Created Work folder: {folderId1}");
            }

            if (personalFolder == null)
            {
                connection.Execute(@"
                    INSERT INTO [dbo].[Folders] (Id, Name, UserId, CreatedAt, UpdatedAt)
                    VALUES (@Id, @Name, @UserId, @CreatedAt, @UpdatedAt)
                ", new { Id = folderId2, Name = "Personal", UserId = userId1, CreatedAt = now, UpdatedAt = now });
                _logger?.LogInformation($"Created Personal folder: {folderId2}");
            }

            if (projectsFolder == null)
            {
                connection.Execute(@"
                    INSERT INTO [dbo].[Folders] (Id, Name, UserId, CreatedAt, UpdatedAt)
                    VALUES (@Id, @Name, @UserId, @CreatedAt, @UpdatedAt)
                ", new { Id = folderId3, Name = "Projects", UserId = userId2, CreatedAt = now, UpdatedAt = now });
                _logger?.LogInformation($"Created Projects folder: {folderId3}");
            }

            _logger?.LogInformation($"Folders ready: Work={folderId1}, Personal={folderId2}, Projects={folderId3}");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error seeding folders");
            throw;
        }

        // Check if notes already exist for these users
        var existingNotesCount = connection.QueryFirstOrDefault<int>(
            "SELECT COUNT(*) FROM [dbo].[Notes] WHERE UserId IN (@UserId1, @UserId2)",
            new { UserId1 = userId1, UserId2 = userId2 });

        if (existingNotesCount >= 5)
        {
            _logger?.LogInformation($"Notes already exist ({existingNotesCount} found), skipping note seeding");
            return;
        }

        // Seed Notes
        var noteId1 = Guid.NewGuid().ToString();
        var noteId2 = Guid.NewGuid().ToString();
        var noteId3 = Guid.NewGuid().ToString();
        var noteId4 = Guid.NewGuid().ToString();
        var noteId5 = Guid.NewGuid().ToString();

        try
        {
            connection.Execute(@"
                INSERT INTO [dbo].[Notes] (Id, Title, Description, Content, UserId, FolderId, Deleted, DeletedAt, CreatedAt, UpdatedAt)
                VALUES 
                    (@Id1, @Title1, @Description1, @Content1, @UserId1, @FolderId1, 0, NULL, @CreatedAt, @UpdatedAt),
                    (@Id2, @Title2, @Description2, @Content2, @UserId1, @FolderId1, 0, NULL, @CreatedAt, @UpdatedAt),
                    (@Id3, @Title3, @Description3, @Content3, @UserId1, @FolderId2, 0, NULL, @CreatedAt, @UpdatedAt),
                    (@Id4, @Title4, @Description4, @Content4, @UserId2, @FolderId3, 0, NULL, @CreatedAt, @UpdatedAt),
                    (@Id5, @Title5, @Description5, @Content5, @UserId2, NULL, 0, NULL, @CreatedAt, @UpdatedAt)
            ", new
            {
                Id1 = noteId1,
                Title1 = "Meeting Notes - Q4 Planning",
                Description1 = "Important points from the Q4 planning meeting",
                Content1 = "Today we discussed:\n1. Q4 objectives\n2. Budget allocation\n3. Team expansion\n\nAction items:\n- Review budget proposal\n- Schedule follow-up meeting",
                UserId1 = userId1,
                FolderId1 = folderId1,
                Id2 = noteId2,
                Title2 = "Project Timeline",
                Description2 = "Timeline for the new feature implementation",
                Content2 = "Phase 1: Design (Week 1-2)\nPhase 2: Development (Week 3-6)\nPhase 3: Testing (Week 7-8)\nPhase 4: Deployment (Week 9)",
                Id3 = noteId3,
                Title3 = "Shopping List",
                Description3 = "Things to buy this weekend",
                Content3 = "- Milk\n- Bread\n- Eggs\n- Chicken\n- Vegetables",
                FolderId2 = folderId2,
                Id4 = noteId4,
                Title4 = "Code Review Checklist",
                Description4 = "Things to check during code reviews",
                Content4 = "✓ Code follows style guidelines\n✓ No security vulnerabilities\n✓ Proper error handling\n✓ Unit tests included\n✓ Documentation updated",
                UserId2 = userId2,
                FolderId3 = folderId3,
                Id5 = noteId5,
                Title5 = "Quick Reminder",
                Description5 = "Don't forget important tasks",
                Content5 = "Remember to:\n- Call mom\n- Send email to client\n- Update project status",
                CreatedAt = now,
                UpdatedAt = now
            });
            _logger?.LogInformation($"Successfully seeded 5 notes: {noteId1}, {noteId2}, {noteId3}, {noteId4}, {noteId5}");
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error seeding notes");
            throw;
        }
    }
}

