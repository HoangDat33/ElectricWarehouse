using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Helpers;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<List<UserResp>> GetUsers()
        {
            return await _service.GetAllAsync();
        }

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
    }
}
