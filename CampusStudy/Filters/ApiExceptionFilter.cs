using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CampusStudy.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<ApiExceptionFilter> _logger;
        public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) => _logger = logger;

        public void OnException(ExceptionContext context)
        {
            if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
            {
                _logger.LogError(context.Exception, "Unhandled API exception on {Path}", context.HttpContext.Request.Path);
                context.Result = new ObjectResult(new { status = 500, error = "Unexpected server error." })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
                context.ExceptionHandled = true;
            }
        }
    }
}
