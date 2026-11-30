using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Controllers;

[Authorize]
[ApiController]
[ShoppingErrorFilter]
[Route("api/shopping-items")]
public class ShoppingItemsController(IShoppingItemService service) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var items = await service.ListAsync(UserId);
        return Ok(items.Select(ShoppingItemResponse.From));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await service.GetAsync(UserId, id);
        return Ok(ShoppingItemResponse.From(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateShoppingItem request)
    {
        var item = await service.CreateAsync(UserId, request.Name);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, ShoppingItemResponse.From(item));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateShoppingItem request)
    {
        var item = await service.UpdateAsync(UserId, id, request.Name, request.IsPurchased!.Value);
        return Ok(ShoppingItemResponse.From(item));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(UserId, id);
        return NoContent();
    }
}
