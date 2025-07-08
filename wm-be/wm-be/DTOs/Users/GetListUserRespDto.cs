using static wm_be.Databases.Models.Enums;
using System.ComponentModel.DataAnnotations;
using wm_be.DTOs.Zone;

namespace wm_be.DTOs.Users
{
    public class UserResp
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string RoleName { get; set; }
        public UserStatus Status { get; set; }
        public List<ZoneDto> Zone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
