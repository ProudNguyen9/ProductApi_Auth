using System.ComponentModel.DataAnnotations;

namespace ProductApi_Advanced.DTOs;

public class ProductQueryDto
{
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Trang phải lớn hơn hoặc bằng 1")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Số sản phẩm mỗi trang phải từ 1 đến 100")]
    public int PageSize { get; set; } = 5;

    public string? SortBy { get; set; }

    public string? SortOrder { get; set; }
}
