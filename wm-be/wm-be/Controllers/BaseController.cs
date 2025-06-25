using Microsoft.AspNetCore.Mvc;
using wm_be.Helpers;
using wm_be.Constants;

namespace wm_be.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult Success<T>(T data, string message = "")
        {
            return Ok(ApiResponse<T>.Ok(data, message));
        }

        protected IActionResult Error(string message, object? errors = null, ErrorCode errorCode = ErrorCode.ValidationFailed)
        {
            return BadRequest(ApiResponse<string>.Fail(message, errors, (ErrorCode)errorCode));
        }

        protected IActionResult NotFoundError(string message, ErrorCode errorCode = ErrorCode.NotFound)
        {
            return NotFound(ApiResponse<string>.Fail(message, null, (ErrorCode)errorCode));
        }

        protected IActionResult ServerError(string message, object? errors = null, ErrorCode errorCode = ErrorCode.ServerError)
        {
            return StatusCode(500, ApiResponse<string>.Fail(message, errors, (ErrorCode)errorCode));
        }

        protected IActionResult UnauthorizedError(string message = "Bạn không có quyền truy cập", ErrorCode errorCode = ErrorCode.Unauthorized)
        {
            return Unauthorized(ApiResponse<string>.Fail(message, null, (ErrorCode)errorCode));
        }

        protected IActionResult ForbiddenError(string message = "Truy cập bị từ chối", ErrorCode errorCode = ErrorCode.Forbidden)
        {
            return StatusCode(403, ApiResponse<string>.Fail(message, null, (ErrorCode)errorCode));
        }
    }
}
