using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IAMS.Api.Common;

public class AppExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AppException appException)
        {
            return;
        }

        context.Result = new ObjectResult(new { message = appException.Message })
        {
            StatusCode = appException.StatusCode
        };
        context.ExceptionHandled = true;
    }
}
