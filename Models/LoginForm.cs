using System.ComponentModel.DataAnnotations;

namespace ShoppingList.Models;

public class LoginForm
{
    [Required(ErrorMessage = "Введите электронную почту.")]
    [EmailAddress(ErrorMessage = "Проверьте адрес электронной почты.")]
    [StringLength(256, ErrorMessage = "Адрес слишком длинный.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [StringLength(128, ErrorMessage = "Пароль слишком длинный.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
