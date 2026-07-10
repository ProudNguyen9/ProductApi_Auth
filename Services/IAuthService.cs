using ProductApi_Advanced.DTOs;

namespace ProductApi_Advanced.Services;
 public interface IAuthService
{
     Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto dto);
    Task LogoutAsync(RefreshTokenRequestDto dto);
    
}