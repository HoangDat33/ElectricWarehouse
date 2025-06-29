using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using wm_be.DTOs.Product;

namespace wm_be.Databases.Models
{
    [Table("OutboundOrderItems")]
    public class OutboundOrderItem
    {
        // Các dòng chi tiết trong phiếu xuất.Gắn với ZoneItem cụ thể để trích đúng hàng hóa theo zone.
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OutboundOrderId { get; set; }
        [ForeignKey("OutboundOrderId")]
        public OutboundOrder OutboundOrder { get; set; } // Liên kết với phiếu xuất kho
        public Guid ProductId { get; set; }
        public string ProductInfoJson { get; set; }
        [NotMapped]
        public ProductDto ProductJsonDeSerialize { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } // Số lượng hàng hóa xuất
        public decimal UnitPrice { get; set; } // Giá đơn vị của sản phẩm
        public string BatchNumber { get; set; } // Lô hàng (nếu có)
    }
}
