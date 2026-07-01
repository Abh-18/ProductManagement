using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Interfaces;

public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto?> LoginAsync(LoginDto dto);

    Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);
}
