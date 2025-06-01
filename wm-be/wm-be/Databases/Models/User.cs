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

        [Required]
        public string Password { get; set; }            // Mật khẩu mã hóa

        [MaxLength(50)]
        public string? FirstName { get; set; }           // Họ

        [MaxLength(50)]
        public string? LastName { get; set; }            // Tên

        [MaxLength(10)]
        public string? Phone { get; set; }               // SĐT

        public UserRole? Role { get; set; }             // Vai trò: null | Admin | Manager | Staff

        public UserStatus Status { get; set; } = UserStatus.Active;  // Mặc định active

        [MaxLength(255)]
        public string? Avatar { get; set; }              // Link ảnh đại diện

        public Guid? AssignedWarehouseId { get; set; }  // FK đến bảng Warehouses (nullable)

        [ForeignKey("AssignedWarehouseId")]
        public Warehouse AssignedWarehouse { get; set; } // Navigation

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
