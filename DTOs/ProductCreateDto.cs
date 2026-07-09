using System.ComponentModel.DataAnnotations;

namespace ProductApi_Advanced.DTOs;

public class ProductCreateDto
{
    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Category là bắt buộc")]
    [Range(1, int.MaxValue, ErrorMessage = "CategoryId phải lớn hơn 0")]
    public int CategoryId { get; set; }

}
