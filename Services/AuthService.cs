using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Models;
using ProductApi_Advanced.Repositories;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;

namespace ProductApi_Advanced.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IMapper mapper, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _configuration = configuration;
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {

        if (registerDto.Password.Length < 6)
        {
            throw new BadRequestException("Password không dưới 6 kí tự");
        }
        if (_userRepository.ExistsByEmail(registerDto.Email))
        {
            throw new ConflictException("Email đã tồn tại");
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

        var expiration = DateTime.UtcNow.AddMinutes(
            int.Parse(_configuration["Jwt:ExpiresInMinutes"]!)
        );

        var accessToken = GenerateJwtToken(user, expiration);
        var refreshToken = GenerateRefreshToken();

        user.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        });

        await _userRepository.SaveAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            Expiration = expiration,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,


        };

    }
    public async Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto dto)
    {
        var refreshToken = await _userRepository.GetRefreshTokenAsync(dto.RefreshToken);

        if (refreshToken == null)
        {
            throw new BadRequestException("Refresh token không hợp lệ");
        }

        if (refreshToken.IsRevoked)
        {
            throw new BadRequestException("Refresh token đã bị thu hồi");
        }

        if (refreshToken.ExpiresAt < DateTime.UtcNow)
        {
            throw new BadRequestException("Refresh token đã hết hạn");
        }

        var user = refreshToken.User;

        var expiration = DateTime.UtcNow.AddMinutes(
            int.Parse(_configuration["Jwt:ExpiresInMinutes"]!)
        );

        var newAccessToken = GenerateJwtToken(user, expiration);
        var newRefreshToken = GenerateRefreshToken();

        refreshToken.IsRevoked = true;

        user.RefreshTokens.Add(new RefreshToken
        {
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        });

        await _userRepository.SaveAsync();

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            Expiration = expiration,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }
    public async Task LogoutAsync(RefreshTokenRequestDto dto)
    {
        var refreshToken = await _userRepository.GetRefreshTokenAsync(dto.RefreshToken);

        if (refreshToken == null)
        {
            throw new BadRequestException("Refresh token không hợp lệ");
        }

        if (refreshToken.IsRevoked)
        {
            return;
        }

        refreshToken.IsRevoked = true;

        await _userRepository.SaveAsync();
    }


    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }
    private string GenerateJwtToken(User user, DateTime expiration)
    {
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
        );

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    private string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes);
    }

}
