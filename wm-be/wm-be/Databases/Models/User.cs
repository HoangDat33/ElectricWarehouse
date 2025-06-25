using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Quản lý người dùng hệ thống: admin, quản lý kho, nhân viên kho.Có phân quyền(UserRole).
    [Table("Users")]
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();  // ID kiểu GUID, PK
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }            // Tên đăng nhập
        [Required]
        [MaxLength(100)]
        public string Email { get; set; }               // Email
        [MaxLength(10)]
        public string? Phone { get; set; }               // SĐT
        [Required]
        public string Password { get; set; }            // Mật khẩu mã hóa
        [MaxLength(50)]
        public string? FullName { get; set; }           // Tên
        [Required]
        public Guid? RoleID { get; set; }
        [ForeignKey("RoleID")]
        public Role Role { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Active;  // Mặc định active
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
