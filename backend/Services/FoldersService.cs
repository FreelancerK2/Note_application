using Dapper;
using NoteApplication.Api.Data;
using NoteApplication.Api.DTOs;
using NoteApplication.Api.Models;
using System.Data;

namespace NoteApplication.Api.Services;

public class FoldersService : IFoldersService
{
    private readonly IDbConnectionFactory _connectionFactory;

    public FoldersService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<FolderResponseDto>> GetAllFoldersAsync(string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var folders = await connection.QueryAsync<Folder>(
            "SELECT * FROM Folders WHERE UserId = @UserId ORDER BY Name",
            new { UserId = userId });

        return folders.Select(f => new FolderResponseDto
        {
            Id = f.Id,
            Name = f.Name,
            CreatedAt = DateTime.Parse(f.CreatedAt),
            UpdatedAt = DateTime.Parse(f.UpdatedAt)
        });
    }

    public async Task<FolderResponseDto> GetFolderByIdAsync(string folderId, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var folder = await connection.QueryFirstOrDefaultAsync<Folder>(
            "SELECT * FROM Folders WHERE Id = @Id AND UserId = @UserId",
            new { Id = folderId, UserId = userId });

        if (folder == null)
        {
            throw new KeyNotFoundException("Folder not found");
        }

        return new FolderResponseDto
        {
            Id = folder.Id,
            Name = folder.Name,
            CreatedAt = DateTime.Parse(folder.CreatedAt),
            UpdatedAt = DateTime.Parse(folder.UpdatedAt)
        };
    }

    public async Task<FolderResponseDto> CreateFolderAsync(CreateFolderDto createDto, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var folderId = Guid.NewGuid().ToString();
        var now = DateTime.UtcNow;

        await connection.ExecuteAsync(
            @"INSERT INTO Folders (Id, Name, UserId, CreatedAt, UpdatedAt)
              VALUES (@Id, @Name, @UserId, @CreatedAt, @UpdatedAt)",
            new
            {
                Id = folderId,
                Name = createDto.Name,
                UserId = userId,
                CreatedAt = now.ToString("O"),
                UpdatedAt = now.ToString("O")
            });

        return new FolderResponseDto
        {
            Id = folderId,
            Name = createDto.Name,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public async Task<FolderResponseDto> UpdateFolderAsync(string folderId, UpdateFolderDto updateDto, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var folder = await connection.QueryFirstOrDefaultAsync<Folder>(
            "SELECT * FROM Folders WHERE Id = @Id AND UserId = @UserId",
            new { Id = folderId, UserId = userId });

        if (folder == null)
        {
            throw new KeyNotFoundException("Folder not found");
        }

        if (!string.IsNullOrEmpty(updateDto.Name))
        {
            folder.Name = updateDto.Name;
        }

        var updatedAt = DateTime.UtcNow;
        await connection.ExecuteAsync(
            "UPDATE Folders SET Name = @Name, UpdatedAt = @UpdatedAt WHERE Id = @Id AND UserId = @UserId",
            new
            {
                Name = folder.Name,
                UpdatedAt = updatedAt.ToString("O"),
                Id = folderId,
                UserId = userId
            });

        return new FolderResponseDto
        {
            Id = folder.Id,
            Name = folder.Name,
            CreatedAt = DateTime.Parse(folder.CreatedAt),
            UpdatedAt = updatedAt
        };
    }

    public async Task DeleteFolderAsync(string folderId, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var folder = await connection.QueryFirstOrDefaultAsync<Folder>(
            "SELECT * FROM Folders WHERE Id = @Id AND UserId = @UserId",
            new { Id = folderId, UserId = userId });

        if (folder == null)
        {
            throw new KeyNotFoundException("Folder not found");
        }

        // Remove folder reference from notes (set to null)
        await connection.ExecuteAsync(
            "UPDATE Notes SET FolderId = NULL WHERE FolderId = @FolderId",
            new { FolderId = folderId });

        // Delete the folder
        await connection.ExecuteAsync(
            "DELETE FROM Folders WHERE Id = @Id AND UserId = @UserId",
            new { Id = folderId, UserId = userId });
    }
}
