
namespace ProductApi_Advanced.Models;
  public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; } 
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

}
