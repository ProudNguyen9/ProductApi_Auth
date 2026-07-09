using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Repositories;

public interface ICategoryRepository
{
    List<Category> GetAll();

    Category? GetById(int id);

    void Add(Category category);

    void Update(Category category);
    Category? GetByIdIncludingDeleted(int id);

    void Delete(int id);

    bool Exists(int id);

    bool ExistsByName(string name);

    bool ExistsByName(string name, int exceptCategoryId);

    bool HasProducts(int id);

    void Save();
}
