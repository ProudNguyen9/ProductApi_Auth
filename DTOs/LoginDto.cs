using System.ComponentModel.DataAnnotations;

namespace ProductApi_Advanced.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password không được để trống")]
    public string Password { get; set; } = string.Empty;

}
