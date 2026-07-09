using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Models;
using ProductApi_Advanced.Repositories;

namespace ProductApi_Advanced.Services;

public class AuthService : IAuthService
{ 
    private readonly  IUserRepository _userRepository;
     public AuthService (IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {

        if (registerDto.Password.Length < 6)
        {
            throw new BadRequestException("Password không dưới 6 kí tự");
        }
        if (_userRepository.ExistsByEmail(registerDto.Email))
        {
            throw new BadRequestException("Email đã tồn tại");
        }
        var user = new User
        {
            FullName = registerDto.FullName,
            Email = registerDto.Email,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

           user.PasswordHash = HashPassword(registerDto.Password);

        return new AuthResponseDto
        {
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        throw new NotImplementedException();
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }
}
