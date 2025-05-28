using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    // Phiếu xuất kho – ghi lại việc giao hàng cho khách từ kho. Có chứa danh sách OutboundOrderItem.

    [Table("OutboundOrders")]
    public class OutboundOrder
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CustomerId { get; set; }
        public Guid CreatedById { get; set; }
        public string Signed { get; set; }
        public int Quantity { get; set; }
        public ICollection<OutboundOrderItem> Items { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
