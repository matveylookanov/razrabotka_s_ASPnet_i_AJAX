using System.ComponentModel.DataAnnotations;

namespace ShoppingList.Models;

public class CreateShoppingItem
{
    private string name = "";

    [Required(ErrorMessage = "Введите название покупки.")]
    [StringLength(80, ErrorMessage = "Название может содержать до 80 символов.")]
    public string Name
    {
        get => name;
        set => name = value?.Trim() ?? "";
    }
}
