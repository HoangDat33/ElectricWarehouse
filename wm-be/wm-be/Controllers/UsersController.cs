using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Security.Claims;
using System.Text.Json;
using wm_be.Constants;
using wm_be.DTOs.Users;
using wm_be.DTOs.UserZoneAssignment;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Validators.UserZoneAssignment;
namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        private readonly ILogger<UsersController> _logger;
        public UsersController(ILogger<UsersController> logger, IUserService service)
        {
            _logger = logger;
            _service = service;
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<List<UserResp>> GetUsers()
        {
            return await _service.GetAllAsync();
        }

        [Authorize(Policy = "ManagerOrAdmin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var user = await _service.GetByIdAsync(id);
            if (user == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy người dùng",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<UserResp>.ApiOk(user, "Lấy thông tin người dùng thành công");
        }

        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> PostUpdateProfileUser([FromBody] UpdateProfileDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized();
            }
            if (!Guid.TryParse(userIdClaim.Value, out Guid userId))
            {
                return Unauthorized();
            }

            var result = await _service.UpdateProfile(dto, userId);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật thất bại",
                    errorCode: ErrorCode.BadRequest,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<bool>.ApiOk(result, "Cập nhật thông tin cá nhân thành công");
        }

        [Authorize(Policy = "ManagerOrAdmin")]
        [HttpPost("UpdateUser")]
        public async Task<IActionResult> PostUpdateUser([FromBody] UpdateUserDto dto)
        {
            // Log dto dưới dạng JSON dễ đọc
            var dtoJson = JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true });
            _logger.LogWarning("[DEBUG] UpdateUserDto Payload:\n{Payload}", dtoJson);

            var result = await _service.UpdateAsync(dto);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật thất bại",
                    errorCode: ErrorCode.BadRequest,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<bool>.ApiOk(result, "Cập nhật người dùng thành công");
        }

        [Authorize(Policy = "ManagerOrAdmin")]
        [HttpPost("CreateUser")]
        public async Task<IActionResult> PostCreateUser([FromBody] CreateUserForAdminDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới thất bại",
                    errorCode: ErrorCode.BadRequest,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<bool>.ApiOk(result, "Thêm mới người dùng thành công");
        }

        [Authorize(Policy = "ManagerOrAdmin")]
        [HttpPost("AssignmentUser")]
        public async Task<IActionResult> PostUserZoneAssignment([FromBody] ZoneAssignmentDto dto)
        {
            var validator = new ZoneAssignmentDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var result = await _service.ZoneAssignmentAsync(dto);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Phân công người dùng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<bool>.ApiOk(result, "Phân công người dùng thành công");
        }

        [Authorize(Policy = "ManagerOrAdmin")]
        [HttpPut("UnAssignmentUser")]
        public async Task<IActionResult> PostUserZoneUnAssignment([FromBody] ZoneUnassignmentDto dto)
        {
            var validator = new ZoneUnassignmentDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var result = await _service.ZoneUnassignmentAsync(dto);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Bỏ phân công người dùng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<bool>.ApiOk(result, "Bỏ phân công người dùng thành công");
        }
    }
}
