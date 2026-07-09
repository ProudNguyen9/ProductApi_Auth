using System.ComponentModel.DataAnnotations;

namespace ProductApi_Advanced.DTOs;

public class CategoryCreateDto
{
    [Required(ErrorMessage = "Tên loại sản phẩm không được để trống")]
    public string Name { get; set; } = string.Empty;
}
