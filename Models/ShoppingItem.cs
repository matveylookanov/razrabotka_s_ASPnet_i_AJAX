using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ShoppingList.Models;

public class ShoppingItem
{
    public int Id { get; set; }
    [MaxLength(80)]
    public string Name { get; set; } = "";
    public bool IsPurchased { get; set; }
    public string UserId { get; set; } = "";
    public IdentityUser? User { get; set; }
}
