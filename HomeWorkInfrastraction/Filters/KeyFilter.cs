using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HomeWorkInfrastraction.Filters;

public class KeyFilter : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("X-API-KEY", out var header))
        {
            context.Result = new UnauthorizedObjectResult("Key is not found");
            return;
        }

        if (header != "Key")
        {
            context.Result = new ContentResult { Content = "Error" };
        }
    }
    
}