using Microsoft.AspNetCore.Mvc;
using wm_be.Helpers;

namespace wm_be.Helper
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }
        public object? Errors { get; set; }

        public static ServiceResult<T> Ok(T data, string message = "") =>
            new ServiceResult<T>
            {
                Success = true,
                Data = data,
                Message = message,
            };

        public static ServiceResult<T> Fail(string message, object? errors = null) =>
            new ServiceResult<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
            };

        public static IActionResult ApiOk<U>(U data, string message = "") =>
            new OkObjectResult(ApiResponse<U>.Ok(data, message));

        public static IActionResult ApiFail(string message, object? errors = null) =>
            new BadRequestObjectResult(ApiResponse<string>.Fail(message, errors));
    }
}
