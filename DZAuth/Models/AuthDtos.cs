using System.ComponentModel.DataAnnotations;

namespace DZAuth.Models;

public record RegisterRequest(
    [Required, MinLength(3)] string Username,
    [Required, MinLength(6)] string Password,
    string? Role);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record TokenResponse(string AccessToken, DateTime ExpiresAt, string Username, string Role);
