namespace NoteApplication.Api.Models;

public class Note
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Content { get; set; } = string.Empty;
    // SQLite stores dates as TEXT, so we use string for Dapper mapping
    public string CreatedAt { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
    // SQLite stores booleans as INTEGER (0 or 1)
    public int Deleted { get; set; } = 0;
    public string? DeletedAt { get; set; }
    public string? FolderId { get; set; }
    public string UserId { get; set; } = string.Empty;
}
