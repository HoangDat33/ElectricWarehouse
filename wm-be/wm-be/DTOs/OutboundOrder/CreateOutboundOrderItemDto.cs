namespace wm_be.DTOs.OutboundOrder
{
    public class CreateOutboundOrderItemDto
    {
        public Guid OutboundOrderId { get; set; }
        public Guid ProductId { get; set; } // ID của sản phẩm (chọn từ quản lý sản phẩm)
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } // Số lượng nhập
        public decimal UnitPrice { get; set; } // Giá đơn vị của sản phẩm
        public string BatchNumber { get; set; } // Số lô (nếu có)
        public DateTime? ExpiryDate { get; set; } // Ngày hết hạn của sản phẩm (nullable nếu không có)
    }
}
