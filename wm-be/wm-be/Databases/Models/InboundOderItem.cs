using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using wm_be.DTOs.Product;

namespace wm_be.Databases.Models
{
    [Table("InboundOrderItems")]
    public class InboundOrderItem
    {

        // Các dòng chi tiết (item) trong một InboundOrder. Mỗi item là 1 sản phẩm cụ thể, số lượng và hạn dùng.
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid InboundOrderId { get; set; }
        [ForeignKey("InboundOrderId")]
        public InboundOrder InboundOrder { get; set; }
        public Guid ProductId { get; set; }
        public string ProductInfoJson { get; set; }
        [NotMapped]
        public ProductDto ProductJsonDeSerialize { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Giá đơn vị của sản phẩm
        public string BatchNumber { get; set; } // Lô hàng (nếu có)
        public DateTime? ExpiryDate { get; set; } // Ngày hết hạn, nullable nếu không có hạn dùng

    }
}
