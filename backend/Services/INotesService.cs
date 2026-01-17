using NoteApplication.Api.DTOs;

namespace NoteApplication.Api.Services;

public interface INotesService
{
    Task<IEnumerable<NoteResponseDto>> GetAllNotesAsync(string userId, bool includeDeleted = false);
    Task<NoteResponseDto> GetNoteByIdAsync(string noteId, string userId);
    Task<NoteResponseDto> CreateNoteAsync(CreateNoteDto createDto, string userId);
    Task<NoteResponseDto> UpdateNoteAsync(string noteId, UpdateNoteDto updateDto, string userId);
    Task DeleteNoteAsync(string noteId, string userId);
    Task<NoteResponseDto> RestoreNoteAsync(string noteId, string userId);
    Task PermanentDeleteNoteAsync(string noteId, string userId);
}

