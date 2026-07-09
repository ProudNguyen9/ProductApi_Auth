using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Models;

namespace ProductApi_Advanced.Services;

public interface IProductService
{
    PagedResultDto<ProductResponseDto> GetAll(ProductQueryDto query);

    ProductResponseDto? GetById(int id);

    void Add(ProductCreateDto product);

    void Update(int id, ProductUpdateDto product);

    void Delete(int productid);
    void Restore(int id);
}
