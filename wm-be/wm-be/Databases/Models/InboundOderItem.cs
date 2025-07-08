using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using wm_be.DTOs.Product;

namespace wm_be.Databases.Models
{
    [Table("InboundOrderItems")]
    public class InboundOrderItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid InboundOrderId { get; set; }
        [ForeignKey("InboundOrderId")]
        public InboundOrder InboundOrder { get; set; }
        public string ProductInfoJson { get; set; }
        [NotMapped]
        public ProductDto ProductJsonDeSerialize { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? WarrantyPeriod { get; set; }
    }
}
