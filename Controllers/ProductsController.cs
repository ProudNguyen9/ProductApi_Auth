using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Exceptions;
using ProductApi_Advanced.Services;

namespace ProductApi_Advanced.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] ProductQueryDto query)
    {
        var products = _productService.GetAll(query);

        return Ok(new ApiResponse<PagedResultDto<ProductResponseDto>>
        {
            Success = true,
            Message = "Lấy sản phẩm thành công",
            Data = products,

        });
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _productService.GetById(id);

        if (product == null)
        {
            throw new NotFoundException("Không tìm thấy sản phẩm"

           );
        }

        return Ok(new ApiResponse<ProductResponseDto>
        {
            Success = true,
            Message = "Lấy sản phẩm thành công",
            Data = product
        });
    }
    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    public IActionResult Create([FromBody] ProductCreateDto dto)
    {
        _productService.Add(dto);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Thêm sản phẩm thành công.",
            Data = null
        });
    }
    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ProductUpdateDto dto)
    {
        _productService.Update(id, dto);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Cập nhật thành công.",
            Data = null
        });
    }
    [Authorize(Roles = "Admin,Staff")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _productService.Delete(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Xóa thành công.",
            Data = null
        });
    }
    [Authorize(Roles = "Admin,Staff")]
    [HttpPatch("{id}/restore")]
    public IActionResult Restore(int id)
    {
        _productService.Restore(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Khôi phục thành công.",
            Data = null
        });
    }
}
