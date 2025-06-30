using Microsoft.AspNetCore.Mvc;
using wm_be.Constants;

namespace wm_be.Helpers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public ErrorCode ErrorCode { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message,
                ErrorCode = ErrorCode.None
            };
        }

        public static ApiResponse<T> Fail(string message, object? errors = null, ErrorCode errorCode = ErrorCode.Unknown)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                ErrorCode = errorCode
            };
        }

        // Giúp FE dễ sử dụng với status code chuẩn
        public static IActionResult ApiOk<U>(U data, string message = "") =>
            new OkObjectResult(ApiResponse<U>.Ok(data, message));

        public static IActionResult ApiFail(
            string message,
            ErrorCode errorCode = ErrorCode.Unknown,
            int statusCode = StatusCodes.Status400BadRequest
        )
        {
            var response = ApiResponse<string>.Fail(message, errorCode);
            return new ObjectResult(response)
            {
                StatusCode = statusCode
            };
        }
    }
}
