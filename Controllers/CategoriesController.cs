using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi_Advanced.DTOs;
using ProductApi_Advanced.Services;

namespace ProductApi_Advanced.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var categories = _categoryService.GetAll();

        return Ok(new ApiResponse<List<CategoryResponseDto>>
        {
            Success = true,
            Message = "Lấy danh sách loại sản phẩm thành công",
            Data = categories
        });
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var category = _categoryService.GetById(id);

        if (category == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Không tìm thấy loại sản phẩm",
                Data = null
            });
        }

        return Ok(new ApiResponse<CategoryResponseDto>
        {
            Success = true,
            Message = "Lấy loại sản phẩm thành công",
            Data = category
        });
    }
    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    public IActionResult Create([FromBody] CategoryCreateDto dto)
    {
        _categoryService.Add(dto);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Thêm loại sản phẩm thành công.",
            Data = null
        });
    }
    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] CategoryUpdateDto dto)
    {
        _categoryService.Update(id, dto);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Cập nhật loại sản phẩm thành công.",
            Data = null
        });
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _categoryService.Delete(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Xóa loại sản phẩm thành công.",
            Data = null
        });
    }
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/restore")]
    public IActionResult Restore(int id)
    {
        _categoryService.Restore(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Khôi phục thành công.",
            Data = null
        });
    }
}
