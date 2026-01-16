using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HomeWorkInfrastraction.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        Console.WriteLine($" Eror {context.Exception.Message} ");

        context.Result = new BadRequestObjectResult(new
        {
            Error = "Error",
            Detail = context.Exception.Message
        });
        context.ExceptionHandled = true;
    }
}