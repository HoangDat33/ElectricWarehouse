using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.Auth;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto dto)
        {
            // Bước check username + password giả định
            if (dto.Username != "admin" || dto.Password != "123456")
                return Unauthorized("Sai tài khoản hoặc mật khẩu");

            var userId = Guid.NewGuid(); // Bạn thay bằng real userId sau khi check db
            var accessToken = _tokenService.GenerateAccessToken(userId, dto.Username);
            var refreshToken = _tokenService.GenerateRefreshToken();

            return Ok(new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }
    }
}
