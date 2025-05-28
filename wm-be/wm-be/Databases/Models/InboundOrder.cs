using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    // Phiếu nhập kho – ghi lại việc nhập hàng từ nhà cung cấp vào một zone cụ thể.Có chứa danh sách sản phẩm + hạn dùng + số lượng.

    [Table("InboundOrders")]
    public class InboundOrder
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SupplierId { get; set; }
        public Guid ZoneId { get; set; }
        public Guid CreatedById { get; set; }
        public string Signed { get; set; }
        public ICollection<InboundOrderItem> Items { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
