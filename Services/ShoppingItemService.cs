using Microsoft.EntityFrameworkCore;
using ShoppingList.Data;
using ShoppingList.Models;

namespace ShoppingList.Services;

public class ShoppingItemService(ApplicationDbContext database) : IShoppingItemService
{
    public Task<List<ShoppingItem>> ListAsync(string userId)
    {
        return database.ShoppingItems
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.Id)
            .ToListAsync();
    }

    public async Task<ShoppingItem> GetAsync(string userId, int id)
    {
        var shoppingItem = await database.ShoppingItems.FindAsync(id);
        if (shoppingItem == null)
            throw new KeyNotFoundException("Покупка не найдена.");

        // Проверяем владельца даже при прямом обращении по ID.
        if (shoppingItem.UserId != userId)
            throw new UnauthorizedAccessException("Нет доступа к этой покупке.");

        return shoppingItem;
    }

    public async Task<ShoppingItem> CreateAsync(string userId, string name)
    {
        var shoppingItem = new ShoppingItem { Name = name, UserId = userId };
        database.ShoppingItems.Add(shoppingItem);
        await database.SaveChangesAsync();
        return shoppingItem;
    }

    public async Task<ShoppingItem> UpdateAsync(string userId, int id, string name, bool isPurchased)
    {
        var shoppingItem = await GetAsync(userId, id);
        shoppingItem.Name = name;
        shoppingItem.IsPurchased = isPurchased;
        await database.SaveChangesAsync();
        return shoppingItem;
    }

    public async Task DeleteAsync(string userId, int id)
    {
        var shoppingItem = await GetAsync(userId, id);
        database.ShoppingItems.Remove(shoppingItem);
        await database.SaveChangesAsync();
    }
}
