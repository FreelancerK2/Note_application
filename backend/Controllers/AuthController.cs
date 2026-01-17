using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteApplication.Api.DTOs;
using NoteApplication.Api.Services;
using System.Security.Claims;

namespace NoteApplication.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var user = await _authService.LoginAsync(loginDto);

            // Convert relative path to full URL if needed
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) && !user.ProfileImageUrl.StartsWith("http") && !user.ProfileImageUrl.StartsWith("data:"))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                user.ProfileImageUrl = $"{baseUrl}{user.ProfileImageUrl}";
            }

            return Ok(user);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var user = await _authService.RegisterAsync(registerDto);

            // Convert relative path to full URL if needed
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) && !user.ProfileImageUrl.StartsWith("http") && !user.ProfileImageUrl.StartsWith("data:"))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                user.ProfileImageUrl = $"{baseUrl}{user.ProfileImageUrl}";
            }

            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("logout")]
    [Authorize]
    public Task<ActionResult> Logout()
    {
        // In a real application, you might want to blacklist the token
        // For now, we'll just return success
        return Task.FromResult<ActionResult>(Ok(new { message = "Logged out successfully" }));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponseDto>> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var user = await _authService.GetCurrentUserAsync(userId);

            // Convert relative path to full URL if needed
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) && !user.ProfileImageUrl.StartsWith("http") && !user.ProfileImageUrl.StartsWith("data:"))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                user.ProfileImageUrl = $"{baseUrl}{user.ProfileImageUrl}";
            }

            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<ActionResult<UserResponseDto>> UpdateProfile([FromBody] UpdateProfileDto updateDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var user = await _authService.UpdateProfileAsync(userId, updateDto);

            // Convert relative path to full URL if needed
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) && !user.ProfileImageUrl.StartsWith("http") && !user.ProfileImageUrl.StartsWith("data:"))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                user.ProfileImageUrl = $"{baseUrl}{user.ProfileImageUrl}";
            }

            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            await _authService.ChangePasswordAsync(userId, changePasswordDto);
            return Ok(new { message = "Password changed successfully" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("forgot-password")]
    public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        await _authService.ForgotPasswordAsync(forgotPasswordDto);
        // Always return success to avoid revealing if email exists
        return Ok(new { message = "If the email exists, a password reset link has been sent." });
    }

    [HttpPost("google")]
    public async Task<ActionResult<UserResponseDto>> LoginWithGoogle([FromBody] GoogleLoginDto googleLoginDto)
    {
        try
        {
            var user = await _authService.LoginWithGoogleAsync(googleLoginDto);

            // Convert relative path to full URL if needed (Google images are already full URLs)
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) && !user.ProfileImageUrl.StartsWith("http") && !user.ProfileImageUrl.StartsWith("data:"))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                user.ProfileImageUrl = $"{baseUrl}{user.ProfileImageUrl}";
            }

            return Ok(user);
        }
        catch (NotImplementedException ex)
        {
            return StatusCode(501, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("profile/image")]
    [Authorize]
    public async Task<ActionResult<UserResponseDto>> UploadProfileImage([FromForm] IFormFile image)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var user = await _authService.UploadProfileImageAsync(userId, image);

            // Convert relative path to full URL
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) && !user.ProfileImageUrl.StartsWith("http"))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                user.ProfileImageUrl = $"{baseUrl}{user.ProfileImageUrl}";
            }

            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while uploading the image", details = ex.Message });
        }
    }
}

