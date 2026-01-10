namespace Theta.Application.DTOs.Auth;

public record LoginDto(string Email, string Password);

public record RegisterDto(string Email, string Password, string FullName);

public record RefreshTokenDto(string RefreshToken);

public record AuthResponse(string Id, string Email, string FullName, string Token, string RefreshToken);
