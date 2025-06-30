using Microsoft.AspNetCore.Mvc;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Roles;
using wm_be.Helpers;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        public RolesController(IRoleService roleService, IUserService userService)
        {
            _roleService = roleService;
            _userService = userService;
        }

        // GET: api/Roles
        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _roleService.GetAllAsync();
            return ApiResponse<GetListRoleRespDto>.ApiOk(result, "Lấy danh sách role thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(Guid id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null) {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy role nào với id",
                    errorCode: ErrorCode.DbRecordNotFound
                );
            }
            return ApiResponse<Role>.ApiOk(role, "Lấy thông tin role thành công"); ;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRole([FromBody] UpdateRoleDto dto)
        {
            var result = await _roleService.UpdateAsync(dto);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật role thất bại",
                    errorCode: ErrorCode.DbUpdateFailed
                );
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> PostRole([FromBody]CreateRoleDto dto)
        {
            var role = await _roleService.CreateAsync(dto);
            if (role == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới role thất bại",
                    errorCode: ErrorCode.DbRecordNotFound
                );
            }
            return ApiResponse<Role>.ApiOk(role, "Thêm mới role thành công"); ;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            var userByRole = await _userService.GetAllByRole(id);
            if (userByRole.Count() > 0)
            {
                return ApiResponse<string>.ApiFail(
                   message: "Xóa role thất bại vì có user đang trong role này",
                   errorCode: ErrorCode.ExitItemInItem
               );
            }
            var result = await _roleService.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa role thất bại",
                    errorCode: ErrorCode.DbRecordNotFound
                );
            }

            return NoContent();
        }
    }
}
