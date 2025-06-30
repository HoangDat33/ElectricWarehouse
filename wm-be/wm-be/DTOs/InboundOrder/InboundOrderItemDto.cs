using wm_be.Databases.Models;
using wm_be.DTOs.Product;
namespace wm_be.DTOs.InboundOrder
{
    public class InboundOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid InboundOrderId { get; set; }
        public Guid ProductId { get; set; }
        public ProductDto Product { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public InboundOrderDto InboundOrder { get; set; } // Nếu cần trả
    }

}
