using wm_be.DTOs.Users;

namespace wm_be.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public UserDto Users { get; set; } = null!;
    }
}
