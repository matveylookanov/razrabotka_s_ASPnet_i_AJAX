using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace ShoppingList.Controllers;

public class ShoppingErrorFilter : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        int status;
        if (context.Exception is KeyNotFoundException or DbUpdateConcurrencyException)
            status = 404;
        else if (context.Exception is UnauthorizedAccessException)
            status = 403;
        else
            return;

        var message = status == 404 ? "Покупка не найдена." : "Нет доступа к этой покупке.";
        var problem = new ProblemDetails { Status = status, Title = message };
        context.Result = new ObjectResult(problem) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
