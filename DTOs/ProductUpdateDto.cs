using System.ComponentModel.DataAnnotations;

namespace ProductApi_Advanced.DTOs;

public class ProductUpdateDto
{
    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm")]
    public int Quantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Loại sản phẩm không hợp lệ")]
    public int CategoryId { get; set; }
}
