using System.ComponentModel.DataAnnotations;

namespace ShoppingList.Models;

public class UpdateShoppingItem : CreateShoppingItem
{
    [Required(ErrorMessage = "Укажите, куплена ли покупка.")]
    public bool? IsPurchased { get; set; }
}
