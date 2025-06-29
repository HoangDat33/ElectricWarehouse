using System;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.Product;

namespace wm_be.DTOs.OutboundOrder
{
    public class OutboundOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid OutboundOrderId { get; set; }
        public Guid ProductId { get; set; }
        public ProductDto Product { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string BatchNumber { get; set; }
        public OutboundOrderDto OutboundOrder { get; set; }
    }
}
