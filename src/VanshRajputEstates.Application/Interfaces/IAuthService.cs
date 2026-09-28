using VanshRajputEstates.Application.DTOs.Auth;

namespace VanshRajputEstates.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
