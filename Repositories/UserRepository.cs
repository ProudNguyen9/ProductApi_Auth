using Microsoft.EntityFrameworkCore;
using ProductApi_Advanced.Data;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public bool ExistsByEmail(string email)
    {
        return _context.Users.Any(u => u.Email.ToLower() == email.ToLower());
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }
    public async Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
    }



}
