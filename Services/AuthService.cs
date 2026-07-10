using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Models;
using ProductApi_Advanced.Repositories;

namespace ProductApi_Advanced.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public AuthService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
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
        var user = _mapper.Map<User>(registerDto);
        user.Role = "User";
        user.CreatedAt = DateTime.UtcNow;

        user.PasswordHash = HashPassword(registerDto.Password);

        _userRepository.Add(user);
        await _userRepository.SaveAsync();

        return _mapper.Map<AuthResponseDto>(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByEmailAsync(loginDto.Email);

        if (user == null)
        {
            throw new BadRequestException("Email hoặc mật khẩu không đúng");
        }

        var passwordHash = HashPassword(loginDto.Password);

        if (user.PasswordHash != passwordHash)
        {
            throw new BadRequestException("Email hoặc mật khẩu không đúng");
        }

        return new AuthResponseDto
        {
            AccessToken = null,
            Expiration = DateTime.UtcNow,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }


    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }
}
