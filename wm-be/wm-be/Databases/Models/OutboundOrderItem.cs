using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using wm_be.DTOs.Product;

namespace wm_be.Databases.Models
{
    [Table("OutboundOrderItems")]
    public class OutboundOrderItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OutboundOrderId { get; set; }
        [ForeignKey("OutboundOrderId")]
        public OutboundOrder OutboundOrder { get; set; }
        public string ProductInfoJson { get; set; }
        [NotMapped]
        public ProductDto ProductJsonDeSerialize { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string BatchNumber { get; set; }
    }
}
