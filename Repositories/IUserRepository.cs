using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public interface IUserRepository
{
    bool ExistsByEmail(string email);
    Task<User?> GetByEmailAsync(string email);
   Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);
    void Add(User user);
    Task SaveAsync();
}
