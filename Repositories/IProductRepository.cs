using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public interface IProductRepository
{
    List<Product> GetAll(ProductQueryDto query);

    int Count(ProductQueryDto query);

    Product? GetById(int id);
    Product? GetByIdIncludingDeleted(int id);
    void Add(Product product);
    void Update(Product product);
    void Delete(int id);
    bool Exists(int id);
    void Save();
    bool ExistsByNameAndCategory(string name, int categoryId);
    bool ExistsByNameAndCategory(string name, int categoryId, int exceptProductId);

}
