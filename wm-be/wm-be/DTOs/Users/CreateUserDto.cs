using wm_be.Constants;
using wm_be.Databases.Models;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Users
{
    public class CreateUserDto
    {
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Active;
    }

    public class CreateUserForAdminDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Guid Role { get; set; }
        public string IsActive { get; set; }
        public List<Guid> ZoneId { get; set; }
    }
}
