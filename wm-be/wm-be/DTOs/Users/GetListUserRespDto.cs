using static wm_be.Databases.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using wm_be.Databases.Models;

namespace wm_be.DTOs.Users
{
    public class GetListUserRespDto
    {
        public int Total { get; set; }          // Tổng số bản ghi
        public List<UserResp> Items { get; set; } = new(); // Danh sách user
    }

    public class UserResp
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public UserRole? Role { get; set; }
        public UserStatus Status { get; set; }
        [MaxLength(255)]
        public string? Avatar { get; set; }
        public Guid? AssignedWarehouseId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
