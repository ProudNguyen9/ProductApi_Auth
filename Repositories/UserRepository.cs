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
        return _context.Users.Any(u => u.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase));
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
