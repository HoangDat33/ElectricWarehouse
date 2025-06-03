using Microsoft.AspNetCore.Mvc;
using wm_be.Databases.Models;
using wm_be.DTOs.Auth;
using wm_be.DTOs.Users;
using wm_be.Services.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService, IUserService userService)
        {
            _tokenService = tokenService;
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var user = await _userService.CheckUserExit(dto.Username, dto.Password);
            if  (user == null) {
                return Unauthorized("Sai tài khoản hoặc mật khẩu!");
            }

            var userId = user.Id;
            var accessToken = _tokenService.GenerateAccessToken(userId, dto.Username);
            var refreshToken = _tokenService.GenerateRefreshToken();

            return Ok(new
            {
                success = true,
                message = "Đăng nhập thành công",
                code = 200,
                data = new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Users = new DTOs.Users.UserDto
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        Phone = user.Phone
                    }
                }
            });
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _userService.CheckEmailOrUsernameExit(dto.Email, dto.Username))
            {
                return StatusCode(StatusCodes.Status400BadRequest,
                        new { message = "Email hoặc Username đã tồn tại!" });
            }

            try
            {
                var createUserDto = new CreateUserDto
                {
                    Email = dto.Email,
                    Username = dto.Username,
                    Password = dto.Password,
                    Role = UserRole.WarehouseStaff,
                    Status = UserStatus.Active,
                };

                var newUser = await _userService.RegisterAsync(createUserDto);

                if (newUser == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new { message = "Đăng ký thất bại, vui lòng thử lại sau!" });
                }

                var response = new RegisterResponseDto
                {
                    UserId = newUser.Id,
                    Username = newUser.Username,
                    Email = newUser.Email,
                    RegisteredAt = newUser.CreatedAt
                };

                return StatusCode(201, response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
