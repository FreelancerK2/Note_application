using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using NoteApplication.Api.Data;
using NoteApplication.Api.DTOs;
using NoteApplication.Api.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace NoteApplication.Api.Services;

public class AuthService : IAuthService
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IWebHostEnvironment _environment;

    public AuthService(IDbConnectionFactory connectionFactory, IConfiguration configuration, IHttpClientFactory httpClientFactory, IWebHostEnvironment environment)
    {
        _connectionFactory = connectionFactory;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _environment = environment;
    }

    public async Task<UserResponseDto> LoginAsync(LoginDto loginDto)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Email = @Email",
            new { Email = loginDto.Email });

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var token = GenerateJwtToken(user.Id, user.Email);

        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            ProfileImageUrl = user.ProfileImageUrl,
            Token = token
        };
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        // Check if email already exists
        var existingUser = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Email = @Email",
            new { Email = registerDto.Email });

        if (existingUser != null)
        {
            throw new InvalidOperationException("Email already exists");
        }

        var userId = Guid.NewGuid().ToString();
        var now = DateTime.UtcNow;
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
        var nowString = now.ToString("O");

        var user = new User
        {
            Id = userId,
            Email = registerDto.Email,
            Name = registerDto.Name,
            PasswordHash = passwordHash,
            CreatedAt = nowString,
            UpdatedAt = nowString
        };

        await connection.ExecuteAsync(
            @"INSERT INTO Users (Id, Email, Name, PasswordHash, ProfileImageUrl, CreatedAt, UpdatedAt)
              VALUES (@Id, @Email, @Name, @PasswordHash, @ProfileImageUrl, @CreatedAt, @UpdatedAt)",
            new
            {
                user.Id,
                user.Email,
                user.Name,
                user.PasswordHash,
                user.ProfileImageUrl,
                CreatedAt = nowString,
                UpdatedAt = nowString
            });

        var token = GenerateJwtToken(user.Id, user.Email);

        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            ProfileImageUrl = user.ProfileImageUrl,
            Token = token
        };
    }

    public async Task<UserResponseDto> GetCurrentUserAsync(string userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Id = @Id",
            new { Id = userId });

        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            ProfileImageUrl = user.ProfileImageUrl
        };
    }

    public async Task<UserResponseDto> UpdateProfileAsync(string userId, UpdateProfileDto updateDto)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Id = @Id",
            new { Id = userId });

        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        // Check if new email already exists (if email is being changed)
        if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != user.Email)
        {
            var existingUser = await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM Users WHERE Email = @Email AND Id != @Id",
                new { Email = updateDto.Email, Id = userId });

            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already exists");
            }
        }

        // Build update query dynamically
        var updates = new List<string>();
        var parameters = new Dictionary<string, object?> { { "Id", userId } };

        if (!string.IsNullOrEmpty(updateDto.Name))
        {
            updates.Add("Name = @Name");
            parameters.Add("Name", updateDto.Name);
            user.Name = updateDto.Name;
        }

        if (!string.IsNullOrEmpty(updateDto.Email))
        {
            updates.Add("Email = @Email");
            parameters.Add("Email", updateDto.Email);
            user.Email = updateDto.Email;
        }

        if (updates.Count > 0)
        {
            var updatedAt = DateTime.UtcNow;
            updates.Add("UpdatedAt = @UpdatedAt");
            user.UpdatedAt = updatedAt.ToString("O");
            parameters.Add("UpdatedAt", updatedAt.ToString("O"));

            var updateQuery = $"UPDATE Users SET {string.Join(", ", updates)} WHERE Id = @Id";
            await connection.ExecuteAsync(updateQuery, parameters);
        }

        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            ProfileImageUrl = user.ProfileImageUrl
        };
    }

    public async Task ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Id = @Id",
            new { Id = userId });

        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Current password is incorrect");
        }

        var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
        var updatedAt = DateTime.UtcNow;

        await connection.ExecuteAsync(
            "UPDATE Users SET PasswordHash = @PasswordHash, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            new
            {
                PasswordHash = newPasswordHash,
                UpdatedAt = updatedAt.ToString("O"),
                Id = userId
            });
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Email = @Email",
            new { Email = forgotPasswordDto.Email });

        if (user == null)
        {
            // Don't reveal if email exists or not for security
            return;
        }

        // In a real application, you would send an email with a password reset link
        // For now, we'll just log it (or you can implement email service)
        // TODO: Implement email service for password reset
    }

    public async Task<UserResponseDto> LoginWithGoogleAsync(GoogleLoginDto googleLoginDto)
    {
        var googleOAuthSettings = _configuration.GetSection("GoogleOAuth");
        var clientId = googleOAuthSettings["ClientId"] ?? throw new InvalidOperationException("Google OAuth ClientId not configured");

        // Verify the token with Google
        var tokenInfoUrl = $"https://www.googleapis.com/oauth2/v1/tokeninfo?access_token={Uri.EscapeDataString(googleLoginDto.AccessToken)}";

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync(tokenInfoUrl);
            if (!response.IsSuccessStatusCode)
            {
                throw new UnauthorizedAccessException("Invalid Google access token");
            }

            var content = await response.Content.ReadAsStringAsync();
            var tokenInfo = JsonSerializer.Deserialize<JsonElement>(content);

            // Verify the client ID matches
            if (!tokenInfo.TryGetProperty("audience", out var audience) ||
                audience.GetString() != clientId)
            {
                throw new UnauthorizedAccessException("Token audience does not match configured client ID");
            }

            // Get user email and name
            if (!tokenInfo.TryGetProperty("email", out var emailElement))
            {
                throw new UnauthorizedAccessException("Email not found in token");
            }

            var email = emailElement.GetString() ?? throw new UnauthorizedAccessException("Email is null");
            var name = tokenInfo.TryGetProperty("name", out var nameElement)
                ? nameElement.GetString() ?? email.Split('@')[0]
                : email.Split('@')[0];

            // Get or create user
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM Users WHERE Email = @Email",
                new { Email = email });

            if (user == null)
            {
                // Create new user
                var userId = Guid.NewGuid().ToString();
                var now = DateTime.UtcNow;
                var nowString = now.ToString("O");

                user = new User
                {
                    Id = userId,
                    Email = email,
                    Name = name,
                    PasswordHash = string.Empty, // Google users don't have passwords
                    CreatedAt = nowString,
                    UpdatedAt = nowString
                };

                await connection.ExecuteAsync(
                    @"INSERT INTO Users (Id, Email, Name, PasswordHash, ProfileImageUrl, CreatedAt, UpdatedAt)
                      VALUES (@Id, @Email, @Name, @PasswordHash, @ProfileImageUrl, @CreatedAt, @UpdatedAt)",
                    new
                    {
                        user.Id,
                        user.Email,
                        user.Name,
                        user.PasswordHash,
                        user.ProfileImageUrl,
                        CreatedAt = nowString,
                        UpdatedAt = nowString
                    });
            }
            else
            {
                // Update user name if it changed
                if (user.Name != name)
                {
                    var updatedAt = DateTime.UtcNow;
                    await connection.ExecuteAsync(
                        "UPDATE Users SET Name = @Name, UpdatedAt = @UpdatedAt WHERE Id = @Id",
                        new
                        {
                            Name = name,
                            UpdatedAt = updatedAt.ToString("O"),
                            Id = user.Id
                        });
                    user.Name = name;
                }
            }

            var token = GenerateJwtToken(user.Id, user.Email);

            return new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                ProfileImageUrl = user.ProfileImageUrl,
                Token = token
            };
        }
        catch (HttpRequestException ex)
        {
            throw new UnauthorizedAccessException("Failed to verify Google token", ex);
        }
    }

    public string GenerateJwtToken(string userId, string email)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<UserResponseDto> UploadProfileImageAsync(string userId, IFormFile image)
    {
        // Validate file
        if (image == null || image.Length == 0)
        {
            throw new InvalidOperationException("No image file provided");
        }

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var fileExtension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            throw new InvalidOperationException("Invalid file type. Only JPG, PNG, and GIF files are allowed.");
        }

        // Validate file size (5MB max)
        const long maxFileSize = 5 * 1024 * 1024; // 5MB
        if (image.Length > maxFileSize)
        {
            throw new InvalidOperationException("File size exceeds the maximum limit of 5MB");
        }

        // Check if user exists
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Id = @Id",
            new { Id = userId });

        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        // Ensure wwwroot directory exists
        var wwwrootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        if (!Directory.Exists(wwwrootPath))
        {
            Directory.CreateDirectory(wwwrootPath);
        }

        // Create uploads directory if it doesn't exist
        var uploadsFolder = Path.Combine(wwwrootPath, "uploads", "profiles");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        // Delete old profile image if it exists and is a local file
        if (!string.IsNullOrEmpty(user.ProfileImageUrl) &&
            !user.ProfileImageUrl.StartsWith("http") &&
            !user.ProfileImageUrl.StartsWith("data:"))
        {
            var oldImagePath = Path.Combine(wwwrootPath, user.ProfileImageUrl.TrimStart('/'));
            if (File.Exists(oldImagePath))
            {
                try
                {
                    File.Delete(oldImagePath);
                }
                catch
                {
                    // Ignore errors when deleting old file
                }
            }
        }

        // Generate unique filename
        var fileName = $"{userId}_{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        // Update user's profile image URL (relative path from wwwroot)
        var relativePath = $"/uploads/profiles/{fileName}";
        var updatedAt = DateTime.UtcNow;

        await connection.ExecuteAsync(
            "UPDATE Users SET ProfileImageUrl = @ProfileImageUrl, UpdatedAt = @UpdatedAt WHERE Id = @Id",
            new
            {
                ProfileImageUrl = relativePath,
                UpdatedAt = updatedAt.ToString("O"),
                Id = userId
            });

        user.ProfileImageUrl = relativePath;
        user.UpdatedAt = updatedAt.ToString("O");

        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            ProfileImageUrl = relativePath
        };
    }
}
