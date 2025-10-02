using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace Request_Time_Tracking_Middleware.Filters.ExceptionFilters;

public class SimpleExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ValidationException exception)
        {
            context.Result = new BadRequestObjectResult(exception.Message);
            context.ExceptionHandled = true;
        }
    }
}
