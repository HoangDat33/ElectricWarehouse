using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wm_be.Databases.Models
{
    [Table("Roles")]
    public class Role
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } // Tên vai trò (vd: Quản lý kho, Nhân viên kho, Quản trị viên)
        public string Description { get; set; } // Mô tả vai trò (vd: Quản lý kho có quyền xem, sửa, xóa sản phẩm)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
