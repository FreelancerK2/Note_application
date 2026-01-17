using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteApplication.Api.DTOs;
using NoteApplication.Api.Services;
using System.Security.Claims;

namespace NoteApplication.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FoldersController : ControllerBase
{
    private readonly IFoldersService _foldersService;

    public FoldersController(IFoldersService foldersService)
    {
        _foldersService = foldersService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FolderResponseDto>>> GetFolders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var folders = await _foldersService.GetAllFoldersAsync(userId);
        return Ok(folders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FolderResponseDto>> GetFolder(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var folder = await _foldersService.GetFolderByIdAsync(id, userId);
            return Ok(folder);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<FolderResponseDto>> CreateFolder([FromBody] CreateFolderDto createDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var folder = await _foldersService.CreateFolderAsync(createDto, userId);
        return CreatedAtAction(nameof(GetFolder), new { id = folder.Id }, folder);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FolderResponseDto>> UpdateFolder(string id, [FromBody] UpdateFolderDto updateDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var folder = await _foldersService.UpdateFolderAsync(id, updateDto, userId);
            return Ok(folder);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteFolder(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            await _foldersService.DeleteFolderAsync(id, userId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}

