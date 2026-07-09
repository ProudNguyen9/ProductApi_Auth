using ProductApi_Advanced.Data;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        return _context.Categories
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Id)
            .ToList();
    }

    public Category? GetById(int id)
    {
        return _context.Categories.FirstOrDefault(c => c.Id == id && !c.IsDeleted);
    }

    public void Add(Category category)
    {
        _context.Categories.Add(category);
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
    }

    public void Delete(int id)
    {
        var category = _context.Categories.Find(id);

        if (category != null)
        {
            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;
            _context.Categories.Update(category);
        }
    }

    public bool Exists(int id)
    {
        return _context.Categories.Any(c => c.Id == id && !c.IsDeleted);
    }

    public bool ExistsByName(string name)
    {
        return _context.Categories.Any(c => !c.IsDeleted && c.Name.ToLower() == name.ToLower());
    }

    public bool ExistsByName(string name, int exceptCategoryId)
    {
        return _context.Categories.Any(c => !c.IsDeleted && c.Id != exceptCategoryId && c.Name.ToLower() == name.ToLower());
    }

    public bool HasProducts(int id)
    {
        return _context.Products.Any(p => p.CategoryId == id && !p.IsDeleted);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
     public Category? GetByIdIncludingDeleted(int id)
    {
        return _context.Categories
            .FirstOrDefault(p => p.Id == id);
    }
}
