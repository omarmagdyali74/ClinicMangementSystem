using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace ClinicMangementSystem.Exeptions
{
    public class GlobalExpetionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var result = exception is AppException appException ?
                 Results.Problem(statusCode: appException.StatusCode, detail: appException.Message, instance: httpContext.Request.Path)
                 : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "An unexpected error occurred.", instance: httpContext.Request.Path);
           await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}
