using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var fullName = User.FindFirst(ClaimTypes.Name)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Lấy thông tin user thành công",
            Data = new
            {
                Id = userId,
                FullName = fullName,
                Email = email,
                Role = role
            }
        });
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto dto)
    {
        var result = await _authService.RefreshAsync(dto);

        return Ok(new ApiResponse<AuthResponseDto>
        {
            Success = true,
            Message = "Làm mới token thành công",
            Data = result
        });
    }
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto dto)
    {
        await _authService.LogoutAsync(dto);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Đăng xuất thành công",
            Data = null
        });
    }



}