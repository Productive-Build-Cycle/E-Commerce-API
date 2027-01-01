using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Filters;

public sealed class ConcurrencyConflictFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not DbUpdateConcurrencyException) return;
        context.Result = new ConflictObjectResult(new { error = "Data changed during this request. Refresh and try again." });
        context.ExceptionHandled = true;
    }
}
