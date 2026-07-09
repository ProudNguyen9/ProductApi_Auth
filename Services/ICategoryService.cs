using ProductApi_Advanced.DTOs;

namespace ProductApi_Advanced.Services;

public interface ICategoryService
{
    List<CategoryResponseDto> GetAll();

    CategoryResponseDto? GetById(int id);

    void Add(CategoryCreateDto category);

    void Update(int id, CategoryUpdateDto category);

    void Delete(int id);
    void Restore(int id);
}
