using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        public async Task<IActionResult> GetRoles([FromQuery] GetListRoleReqDto dto)
        {
            var result = await _roleService.GetAllAsync(dto);
            return ApiResponse<GetListRoleRespDto>.ApiOk(result, "Lấy danh sách role thành công");
        }


        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(Guid id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null) {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy role nào với id",
                    errors: null,
                    code: ErrorCode.DbRecordNotFound
                );
            }
            return ApiResponse<Role>.ApiOk(role, "Lấy thông tin role thành công"); ;
        }

        // PUT: api/Roles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRole([FromBody] UpdateRoleDto dto)
        {
            var result = await _roleService.UpdateAsync(dto);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật role thất bại",
                    errors: null,
                    code: ErrorCode.DbUpdateFailed
                );
            }

            return NoContent();
        }

        // POST: api/Roles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> PostRole([FromBody]CreateRoleDto dto)
        {
            var role = await _roleService.CreateAsync(dto);
            if (role == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới role thất bại",
                    errors: dto,
                    code: ErrorCode.DbRecordNotFound
                );
            }
            return ApiResponse<Role>.ApiOk(role, "Thêm mới role thành công"); ;
        }

        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            var userByRole = await _userService.GetAllByRole(id);
            if (userByRole.Count() > 0)
            {
                return ApiResponse<string>.ApiFail(
                   message: "Xóa role thất bại vì có user đang trong role này",
                   errors: null,
                   code: ErrorCode.ExitItemInItem
               );
            }
            var result = await _roleService.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa role thất bại",
                    errors: null,
                    code: ErrorCode.DbRecordNotFound
                );
            }

            return NoContent();
        }
    }
}
