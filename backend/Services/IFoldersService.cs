using NoteApplication.Api.DTOs;

namespace NoteApplication.Api.Services;

public interface IFoldersService
{
    Task<IEnumerable<FolderResponseDto>> GetAllFoldersAsync(string userId);
    Task<FolderResponseDto> GetFolderByIdAsync(string folderId, string userId);
    Task<FolderResponseDto> CreateFolderAsync(CreateFolderDto createDto, string userId);
    Task<FolderResponseDto> UpdateFolderAsync(string folderId, UpdateFolderDto updateDto, string userId);
    Task DeleteFolderAsync(string folderId, string userId);
}

