using Microsoft.AspNetCore.Mvc;
using static wm_be.Databases.Models.Enums;
using wm_be.DTOs.Auth;
using wm_be.DTOs.Users;
using wm_be.Services.Interfaces;
using wm_be.Helpers;
using wm_be.Constants;
using wm_be.Validators.Users;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthsController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        private readonly IRoleService _roleService;

        public AuthsController(ITokenService tokenService, IUserService userService, IRoleService roleService)
        {
            _tokenService = tokenService;
            _userService = userService;
            _roleService = roleService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            await Console.Out.WriteLineAsync(dto.Username);

            var user = await _userService.CheckUserExitAsync(dto.Username, dto.Password);
            if (user == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xác thực người dùng thất bại",
                    errorCode: ErrorCode.Unauthorized,
                    statusCode: StatusCodes.Status401Unauthorized
                );
            }

            if (!PasswordHelper.Verify(dto.Password, user.Password))
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xác thực người dùng thất bại",
                    errorCode: ErrorCode.Unauthorized,
                    statusCode: StatusCodes.Status401Unauthorized
                );
            }

            var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Username, user.Role.Name);
            var refreshToken = _tokenService.GenerateRefreshToken();

            var response = new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Users = new UserDto
                {
                    Id = user.Id,
                    UserName = user.Username,
                    FullName = user.FullName ?? "",
                    Email = user.Email,
                    Phone = user.Phone ?? ""
                }
            };

            return ApiResponse<LoginResponseDto>.ApiOk(response, "Đăng nhập thành công");
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var role = await _roleService.GetByNameAsync(RoleName.Staff);
            var validator = new CreateUserDtoValidator();

            var createUserDto = new CreateUserDto
            {
                Email = dto.Email,
                Username = dto.Username,
                Password = dto.Password,
                Status = UserStatus.Active,
                Role = role
            };

            var validationResult = await validator.ValidateAsync(createUserDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            if (await _userService.CheckEmailOrUsernameExitAsync(dto.Email, dto.Username))
            {
                return ApiResponse<string>.ApiFail(
                    message: "Email hoặc Username đã tồn tại",
                    errorCode: ErrorCode.Duplicated,
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            try
            {
                var newUser = await _userService.RegisterAsync(createUserDto);

                if (newUser == null)
                {
                    return ApiResponse<string>.ApiFail(
                        message: "Đăng ký thất bại, vui lòng thử lại sau!",
                        errorCode: ErrorCode.ServerError,
                        statusCode: StatusCodes.Status500InternalServerError
                    );
                }

                var response = new RegisterResponseDto
                {
                    UserId = newUser.Id,
                    Username = newUser.Username,
                    Email = newUser.Email,
                    RegisteredAt = newUser.CreatedAt
                };

                return ApiResponse<RegisterResponseDto>.ApiOk(response, "Đăng ký thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Đã xảy ra lỗi trong quá trình xử lý",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
    }
}
