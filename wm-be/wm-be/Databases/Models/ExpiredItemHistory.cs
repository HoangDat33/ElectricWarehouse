using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    // Lưu lịch sử hàng hóa đã hết hạn(ghi chú lý do, cách xử lý...). Hữu ích để audit và báo cáo chất lượng kho.

    [Table("ExpiredItemHistories")]
    public class ExpiredItemHistory
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ZoneItemId { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
