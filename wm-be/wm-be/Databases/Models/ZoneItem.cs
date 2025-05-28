using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    // Liên kết giữa 1 Item và 1 Zone, dùng để xác định số lượng hàng hóa được lưu ở đâu và bao nhiêu.
    [Table("ZoneItems")]
    public class ZoneItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ZoneId { get; set; }
        public Guid ItemId { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
