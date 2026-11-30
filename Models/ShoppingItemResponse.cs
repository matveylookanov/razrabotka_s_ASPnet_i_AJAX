namespace ShoppingList.Models;

public record ShoppingItemResponse(int Id, string Name, bool IsPurchased)
{
    public static ShoppingItemResponse From(ShoppingItem item)
    {
        return new ShoppingItemResponse(item.Id, item.Name, item.IsPurchased);
    }
}
