using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace wm_be.Databases.Models
{
    public class OutboundOrderItem
    {
        // Các dòng chi tiết trong phiếu xuất.Gắn với ZoneItem cụ thể để trích đúng hàng hóa theo zone.
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OutboundOrderId { get; set; }
        public Guid ZoneItemId { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
