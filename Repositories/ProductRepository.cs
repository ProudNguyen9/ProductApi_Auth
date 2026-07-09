using Microsoft.EntityFrameworkCore;
using ProductApi_Advanced.Data;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Product> GetAll(ProductQueryDto queryDto)
    {
        var query = BuildQuery(queryDto);

        query = queryDto.SortBy?.ToLower() switch
        {
            "name" => queryDto.SortOrder == "desc"
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),

            "price" => queryDto.SortOrder == "desc"
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),

            "quantity" => queryDto.SortOrder == "desc"
                ? query.OrderByDescending(p => p.Quantity)
                : query.OrderBy(p => p.Quantity),

            "category" => queryDto.SortOrder == "desc"
                ? query.OrderByDescending(p => p.Category!.Name)
                : query.OrderBy(p => p.Category!.Name),

            "createdat" => queryDto.SortOrder == "desc"
                ? query.OrderByDescending(p => p.CreatedAt)
                : query.OrderBy(p => p.CreatedAt),

            _ => query.OrderBy(p => p.Id)
        };

        return query
            .Skip((queryDto.Page - 1) * queryDto.PageSize)
            .Take(queryDto.PageSize)
            .ToList();
    }

    public int Count(ProductQueryDto queryDto)
    {
        return BuildQuery(queryDto).Count();
    }

    private IQueryable<Product> BuildQuery(ProductQueryDto queryDto)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Where(p => !p.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryDto.Search))
        {
            query = query.Where(p =>
                p.Name.ToLower().Contains(queryDto.Search.ToLower()));
        }

        if (queryDto.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == queryDto.CategoryId.Value);
        }

        return query;
    }

    public Product? GetById(int id)
    {
        return _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id && !p.IsDeleted);
    }

    public Product? GetByIdIncludingDeleted(int id)
    {
        return _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id);
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

  

    public void Delete(int productId)
    {
        var product = _context.Products.Find(productId);

        if (product != null)
        {
            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            _context.Products.Update(product);
        }
    }

    public bool ExistsByNameAndCategory(string name, int categoryId)
    {
        return _context.Products.Any(p =>
            !p.IsDeleted &&
            p.Name.ToLower() == name.ToLower() &&
            p.CategoryId == categoryId);
    }

    public bool ExistsByNameAndCategory(string name, int categoryId, int exceptProductId)
    {
        return _context.Products.Any(p =>
            !p.IsDeleted &&
            p.Id != exceptProductId &&
            p.Name.ToLower() == name.ToLower() &&
            p.CategoryId == categoryId);
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    public bool Exists(int id)
    {
        return _context.Products.Any(p => p.Id == id && !p.IsDeleted);
    }
}
