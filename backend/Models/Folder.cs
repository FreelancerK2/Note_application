namespace NoteApplication.Api.Models;

public class Folder
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    // SQLite stores dates as TEXT, so we use string for Dapper mapping
    public string CreatedAt { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}
