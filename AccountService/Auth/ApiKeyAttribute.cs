using AccountService.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace AccountService.Auth;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ApiKeyAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var settings = context.HttpContext.RequestServices
            .GetRequiredService<IOptions<ApiKeySettings>>()
            .Value;

        var headerFound = context.HttpContext.Request.Headers
            .TryGetValue(settings.HeaderName, out var providedKey);

        if (!headerFound || providedKey != settings.Key)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        await next();
    }
}
