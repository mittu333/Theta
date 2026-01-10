using Theta.Application.DTOs.Auth;

namespace Theta.Application.Common.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginDto request);
    Task<AuthResponse> RegisterAsync(RegisterDto request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
}
