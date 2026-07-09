using AutoMapper;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Models;
using ProductApi_Advanced.Repositories;
using ProductApi_Advanced.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;
     private readonly IMapper _mapper;
    public ProductService(IProductRepository productRepo, ICategoryRepository categoryRepo, IMapper mapper)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
        _mapper = mapper;
    }
    public void Add(ProductCreateDto product)
    {
        product.Name = product.Name.Trim();
        Product productModel = new Product();
        productModel = _mapper.Map<Product> (product);
        productModel.CreatedAt = DateTime.UtcNow;


        if (_productRepo.ExistsByNameAndCategory(product.Name, product.CategoryId))
        {
            throw new BadRequestException("sản phẩm đã tồn tại trong cùng loại ");
        }
        if (!_categoryRepo.Exists(product.CategoryId))
        {
            throw new NotFoundException("Không tìm thấy loại sản phẩm.");
        }
        _productRepo.Add(productModel);
        _productRepo.Save();
    }

    public void Delete(int productId)
    {
        if (!_productRepo.Exists(productId))
        {
            throw new NotFoundException("Không tìm thấy sản phẩm.");
        }

        _productRepo.Delete(productId);
        _productRepo.Save();
    }
    public void Restore(int id)
    {
        var product = _productRepo.GetByIdIncludingDeleted(id);

        if (product == null)
        {
            throw new NotFoundException("Không tìm thấy sản phẩm.");
        }

        if (!product.IsDeleted)
        {
            throw new BadRequestException("Sản phẩm chưa bị xóa.");
        }

        product.IsDeleted = false;
        product.UpdatedAt = DateTime.UtcNow;
        _productRepo.Update(product);
        _productRepo.Save();
    }

    public PagedResultDto<ProductResponseDto> GetAll(ProductQueryDto query)
    {
        // Page phải >= 1
        if (query.Page < 1)
        {
           throw  new  BadRequestException("Page index phải lớn hơn 1");
        }

        // PageSize phải >= 1
        if (query.PageSize < 1)
        {
            throw  new  BadRequestException("PageSize  phải lớn hơn 1");
        }

        // Giới hạn số bản ghi tối đa mỗi trang
        if (query.PageSize > 100)
        {
             throw  new  BadRequestException("PageSize tối đa là 100");
        }

        // Xóa khoảng trắng đầu cuối của từ khóa
        query.Search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        query.SortBy = string.IsNullOrWhiteSpace(query.SortBy)
            ? null
            : query.SortBy.Trim();

        query.SortOrder = string.IsNullOrWhiteSpace(query.SortOrder)
            ? "asc"
            : query.SortOrder.Trim().ToLower();

        if (query.SortOrder != "asc" && query.SortOrder != "desc")
        {
            query.SortOrder = "asc";
        }

        var totalItems = _productRepo.Count(query);
        var totalPages = (int)Math.Ceiling(totalItems / (double)query.PageSize);

        var items = _productRepo.GetAll(query)
          .Select(p => new ProductResponseDto
          {
              Id = p.Id,
              Name = p.Name,
              Price = p.Price,
              Quantity = p.Quantity,
              CategoryName = p.Category?.Name ?? string.Empty,
              CreatedAt = p.CreatedAt,
              UpdatedAt = p.UpdatedAt
          })
          .ToList();

        return new PagedResultDto<ProductResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    public ProductResponseDto? GetById(int id)
    {
        var product = _productRepo.GetById(id);

        if (product == null)
        {
            return null;
        }

        return _mapper.Map<ProductResponseDto>(product);
    }

    public void Update(int id, ProductUpdateDto product)
    {
        var oldProduct = _productRepo.GetById(id);

        if (oldProduct == null)
        {
            throw new NotFoundException("Không tìm thấy sản phẩm.");
        }

        if (!_categoryRepo.Exists(product.CategoryId))
        {
            throw new NotFoundException("Không tìm thấy loại sản phẩm.");
        }

        var productName = product.Name.Trim();

        if (_productRepo.ExistsByNameAndCategory(productName, product.CategoryId, id))
        {
            throw new BadRequestException("Sản phẩm đã tồn tại trong cùng loại.");
        }

        oldProduct.Name = productName;
        oldProduct.Price = product.Price;
        oldProduct.Quantity = product.Quantity;
        oldProduct.CategoryId = product.CategoryId;
        oldProduct.UpdatedAt = DateTime.UtcNow;

        _productRepo.Update(oldProduct);
        _productRepo.Save();
    }

}
