using System.ComponentModel.DataAnnotations;

namespace ShoppingList.Models;

public class RegisterForm : LoginForm
{
    [Required(ErrorMessage = "Повторите пароль.")]
    [Compare(nameof(Password), ErrorMessage = "Пароли должны совпадать.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
