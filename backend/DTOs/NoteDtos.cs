namespace NoteApplication.Api.DTOs;

public class CreateNoteDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Content { get; set; }
    public string? FolderId { get; set; }
}

public class UpdateNoteDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Content { get; set; }
}

public class NoteResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool Deleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? FolderId { get; set; }
}

