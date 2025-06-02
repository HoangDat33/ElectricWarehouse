using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Đại diện một kho tổng (ví dụ: Kho Hà Nội, Kho TP.HCM). Có người quản lý và danh sách nhân viên.
    [Table("Warehouses")]
    public class Warehouse
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; }
        public string Address { get; set; }
        public double TotalCapacity { get; set; }
        public double CurrentCapacity { get; set; }
        public Guid ManageById { get; set; }

        [ForeignKey("ManageById")]
        public User Manager { get; set; }
        public ICollection<User> Staffs { get; set; }
        public ICollection<Zone> Zones { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
