using Dapper;
using NoteApplication.Api.Data;
using NoteApplication.Api.DTOs;
using NoteApplication.Api.Models;
using System.Data;

namespace NoteApplication.Api.Services;

public class NotesService : INotesService
{
    private readonly IDbConnectionFactory _connectionFactory;

    public NotesService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<NoteResponseDto>> GetAllNotesAsync(string userId, bool includeDeleted = false)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        string query;
        if (includeDeleted)
        {
            query = "SELECT * FROM Notes WHERE UserId = @UserId AND Deleted = 1 ORDER BY CreatedAt DESC";
        }
        else
        {
            query = "SELECT * FROM Notes WHERE UserId = @UserId AND Deleted = 0 ORDER BY CreatedAt DESC";
        }

        var notes = await connection.QueryAsync<Note>(query, new { UserId = userId });

        return notes.Select(n => new NoteResponseDto
        {
            Id = n.Id,
            Title = n.Title,
            Description = n.Description,
            Content = n.Content,
            CreatedAt = DateTime.Parse(n.CreatedAt),
            UpdatedAt = DateTime.Parse(n.UpdatedAt),
            Deleted = n.Deleted == 1,
            DeletedAt = n.DeletedAt != null ? DateTime.Parse(n.DeletedAt) : null,
            FolderId = n.FolderId
        });
    }

    public async Task<NoteResponseDto> GetNoteByIdAsync(string noteId, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var note = await connection.QueryFirstOrDefaultAsync<Note>(
            "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = noteId, UserId = userId });

        if (note == null)
        {
            throw new KeyNotFoundException("Note not found");
        }

        return new NoteResponseDto
        {
            Id = note.Id,
            Title = note.Title,
            Description = note.Description,
            Content = note.Content,
            CreatedAt = DateTime.Parse(note.CreatedAt),
            UpdatedAt = DateTime.Parse(note.UpdatedAt),
            Deleted = note.Deleted == 1,
            DeletedAt = note.DeletedAt != null ? DateTime.Parse(note.DeletedAt) : null,
            FolderId = note.FolderId
        };
    }

    public async Task<NoteResponseDto> CreateNoteAsync(CreateNoteDto createDto, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        // Verify folder belongs to user if folderId is provided
        if (!string.IsNullOrEmpty(createDto.FolderId))
        {
            var folderExists = await connection.QueryFirstOrDefaultAsync<Folder>(
                "SELECT * FROM Folders WHERE Id = @FolderId AND UserId = @UserId",
                new { FolderId = createDto.FolderId, UserId = userId });

            if (folderExists == null)
            {
                throw new InvalidOperationException("Folder not found");
            }
        }

        var noteId = Guid.NewGuid().ToString();
        var now = DateTime.UtcNow;

        await connection.ExecuteAsync(
            @"INSERT INTO Notes (Id, Title, Description, Content, UserId, FolderId, Deleted, DeletedAt, CreatedAt, UpdatedAt)
              VALUES (@Id, @Title, @Description, @Content, @UserId, @FolderId, @Deleted, @DeletedAt, @CreatedAt, @UpdatedAt)",
            new
            {
                Id = noteId,
                Title = createDto.Title,
                Description = createDto.Description,
                Content = createDto.Content ?? string.Empty,
                UserId = userId,
                FolderId = createDto.FolderId,
                Deleted = 0,
                DeletedAt = (string?)null,
                CreatedAt = now.ToString("O"),
                UpdatedAt = now.ToString("O")
            });

        return new NoteResponseDto
        {
            Id = noteId,
            Title = createDto.Title,
            Description = createDto.Description,
            Content = createDto.Content ?? string.Empty,
            CreatedAt = now,
            UpdatedAt = now,
            Deleted = false,
            DeletedAt = null,
            FolderId = createDto.FolderId
        };
    }

    public async Task<NoteResponseDto> UpdateNoteAsync(string noteId, UpdateNoteDto updateDto, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var note = await connection.QueryFirstOrDefaultAsync<Note>(
            "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = noteId, UserId = userId });

        if (note == null)
        {
            throw new KeyNotFoundException("Note not found");
        }

        // Build update query dynamically
        var updates = new List<string>();
        var parameters = new Dictionary<string, object?> { { "Id", noteId }, { "UserId", userId } };

        if (!string.IsNullOrEmpty(updateDto.Title))
        {
            updates.Add("Title = @Title");
            parameters.Add("Title", updateDto.Title);
            note.Title = updateDto.Title;
        }

        if (updateDto.Description != null)
        {
            updates.Add("Description = @Description");
            parameters.Add("Description", updateDto.Description);
            note.Description = updateDto.Description;
        }

        if (updateDto.Content != null)
        {
            updates.Add("Content = @Content");
            parameters.Add("Content", updateDto.Content);
            note.Content = updateDto.Content;
        }

        if (updates.Count > 0)
        {
            var updatedAt = DateTime.UtcNow;
            updates.Add("UpdatedAt = @UpdatedAt");
            parameters.Add("UpdatedAt", updatedAt.ToString("O"));
            note.UpdatedAt = updatedAt.ToString("O");

            var updateQuery = $"UPDATE Notes SET {string.Join(", ", updates)} WHERE Id = @Id AND UserId = @UserId";
            await connection.ExecuteAsync(updateQuery, parameters);
        }

        return new NoteResponseDto
        {
            Id = note.Id,
            Title = note.Title,
            Description = note.Description,
            Content = note.Content,
            CreatedAt = DateTime.Parse(note.CreatedAt),
            UpdatedAt = DateTime.Parse(note.UpdatedAt),
            Deleted = note.Deleted == 1,
            DeletedAt = note.DeletedAt != null ? DateTime.Parse(note.DeletedAt) : null,
            FolderId = note.FolderId
        };
    }

    public async Task DeleteNoteAsync(string noteId, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var note = await connection.QueryFirstOrDefaultAsync<Note>(
            "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = noteId, UserId = userId });

        if (note == null)
        {
            throw new KeyNotFoundException("Note not found");
        }

        var deletedAt = DateTime.UtcNow;
        await connection.ExecuteAsync(
            "UPDATE Notes SET Deleted = 1, DeletedAt = @DeletedAt, UpdatedAt = @UpdatedAt WHERE Id = @Id AND UserId = @UserId",
            new
            {
                DeletedAt = deletedAt.ToString("O"),
                UpdatedAt = deletedAt.ToString("O"),
                Id = noteId,
                UserId = userId
            });
    }

    public async Task<NoteResponseDto> RestoreNoteAsync(string noteId, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var note = await connection.QueryFirstOrDefaultAsync<Note>(
            "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = noteId, UserId = userId });

        if (note == null)
        {
            throw new KeyNotFoundException("Note not found");
        }

        var updatedAt = DateTime.UtcNow;
        await connection.ExecuteAsync(
            "UPDATE Notes SET Deleted = 0, DeletedAt = NULL, UpdatedAt = @UpdatedAt WHERE Id = @Id AND UserId = @UserId",
            new
            {
                UpdatedAt = updatedAt.ToString("O"),
                Id = noteId,
                UserId = userId
            });

        note.Deleted = 0;
        note.DeletedAt = null;
        note.UpdatedAt = updatedAt.ToString("O");

        return new NoteResponseDto
        {
            Id = note.Id,
            Title = note.Title,
            Description = note.Description,
            Content = note.Content,
            CreatedAt = DateTime.Parse(note.CreatedAt),
            UpdatedAt = DateTime.Parse(note.UpdatedAt),
            Deleted = false,
            DeletedAt = null,
            FolderId = note.FolderId
        };
    }

    public async Task PermanentDeleteNoteAsync(string noteId, string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var note = await connection.QueryFirstOrDefaultAsync<Note>(
            "SELECT * FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = noteId, UserId = userId });

        if (note == null)
        {
            throw new KeyNotFoundException("Note not found");
        }

        await connection.ExecuteAsync(
            "DELETE FROM Notes WHERE Id = @Id AND UserId = @UserId",
            new { Id = noteId, UserId = userId });
    }
}
