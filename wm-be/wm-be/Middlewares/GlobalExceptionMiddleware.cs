using System.Net;
using wm_be.Exceptions;
using wm_be.Helpers;

namespace wm_be.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger
        )
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ApiException ex)
            {
                _logger.LogWarning(ex, "API Exception: {message}", ex.Message);
                context.Response.StatusCode = ex.StatusCode;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(ex.Message, ex.Errors, ex.StatusCode)
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception has occurred: {message}", ex.Message);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(
                        "An unexpected error occurred. Please try again later.",
                        null,
                        (int)HttpStatusCode.InternalServerError
                    )
                );
            }
        }
    }
}
