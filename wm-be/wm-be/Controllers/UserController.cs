using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using wm_be.DTOs.Auth;
using wm_be.DTOs.Users;
using wm_be.Services.Implementations;
using wm_be.Services.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [Authorize]
        [HttpGet("list")]
        public async Task<IActionResult> GetListUser([FromQuery] GetListUserReqDto dto)
        {
            var dataUser = await _userService.GetLists(dto);
            return Ok(dataUser);
        }

        [Authorize]
        [HttpGet("detail")]
        public async Task<IActionResult> GetDetail([FromQuery] GetUserDetailReqDto dto)
        {
            var dataUser = await _userService.GetDetail(dto.UserId);
            return Ok(dataUser);
        }

        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromQuery] GetListUserReqDto dto)
        {
            var dataUser = await _userService.GetLists(dto);
            return Ok(dataUser);
        }

        [Authorize]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto)
        {
            var updated = await _userService.UpdateAsync(dto);

            if (!updated)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Người dùng không tồn tại hoặc cập nhật thất bại"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Cập nhật thành công"
            });
        }

        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser([FromBody] DeleteUserDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.Identity?.Name;
            if (!Guid.TryParse(userIdStr, out var userId))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "ID người dùng không hợp lệ"
                });
            }
            var userDelete = await _userService.GetDetail(userId);

            if (userDelete == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            if (userDelete.Role != UserRole.WarehouseManager)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Người dùng không có quyền admin đẻ xóa!"
                });
            }
            var deleted = await _userService.DeleteAsync(dto.Id);
            if (!deleted)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return Ok(new
            {
                success = true,
                message = "Xóa người dùng thành công"
            });
        }
    }
}
