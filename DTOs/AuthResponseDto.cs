namespace ProductApi_Advanced.DTOs;

public class AuthResponseDto
{
    public string? AccessToken { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }


    public DateTime Expiration { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

}