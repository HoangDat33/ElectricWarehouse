using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    public class InboundOrderItem
    {

        // Các dòng chi tiết (item) trong một InboundOrder. Mỗi item là 1 sản phẩm cụ thể, số lượng và hạn dùng.
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid InboundOrderId { get; set; }
        public Guid ProductId { get; set; }
        public DateTime ExpiredDate { get; set; }
        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
