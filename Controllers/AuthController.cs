using Microsoft.AspNetCore.Mvc;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Services;

namespace ProductApi_Advanced.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var result = await _authService.RegisterAsync(registerDto);
        return Ok(new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Đăng ký thành công",
            Data = result
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);
        return Ok(new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Đăng nhập thành công",
            Data = result
        });
    }
}