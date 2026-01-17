namespace NoteApplication.Api.DTOs;

public class CreateFolderDto
{
    public string Name { get; set; } = string.Empty;
}

public class UpdateFolderDto
{
    public string? Name { get; set; }
}

public class FolderResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

