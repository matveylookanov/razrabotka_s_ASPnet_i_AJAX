using ShoppingList.Models;

namespace ShoppingList.Services;

public interface IShoppingItemService
{
    Task<List<ShoppingItem>> ListAsync(string userId);
    Task<ShoppingItem> GetAsync(string userId, int id);
    Task<ShoppingItem> CreateAsync(string userId, string name);
    Task<ShoppingItem> UpdateAsync(string userId, int id, string name, bool isPurchased);
    Task DeleteAsync(string userId, int id);
}
