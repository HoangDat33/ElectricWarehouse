using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Khu vực lưu trữ bên trong kho – phân chia theo điều kiện như nhiệt độ, vị trí.Ví dụ: Zone lạnh, zone khô.
    [Table("Zones")]
    public class Zone
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WarehouseId { get; set; }
        [ForeignKey("WarehouseId")]
        public Warehouse Warehouse { get; set; }

        public string Name { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public double TotalCapacity { get; set; }
        public double CurrentCapacity { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
