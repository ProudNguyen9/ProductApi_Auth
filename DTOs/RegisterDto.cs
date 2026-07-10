using System.ComponentModel.DataAnnotations;

namespace ProductApi_Advanced.DTOs;

public class RegisterDto
{
  [Required(ErrorMessage = "Họ tên không được để trống")]
  public string FullName { get; set; } = string.Empty;

  [Required(ErrorMessage = "Email không được để trống")]
  [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
  public string Email { get; set; } = string.Empty;

  [Required(ErrorMessage = "Password không được để trống")]
  [MinLength(6, ErrorMessage = "Password tối thiểu 6 ký tự")]
  public string Password { get; set; } = string.Empty;

}
