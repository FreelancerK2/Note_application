using NoteApplication.Api.DTOs;

namespace NoteApplication.Api.Services;

public interface IAuthService
{
    Task<UserResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<UserResponseDto> GetCurrentUserAsync(string userId);
    Task<UserResponseDto> UpdateProfileAsync(string userId, UpdateProfileDto updateDto);
    Task ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto);
    Task ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
    Task<UserResponseDto> LoginWithGoogleAsync(GoogleLoginDto googleLoginDto);
    Task<UserResponseDto> UploadProfileImageAsync(string userId, IFormFile image);
    string GenerateJwtToken(string userId, string email);
}

