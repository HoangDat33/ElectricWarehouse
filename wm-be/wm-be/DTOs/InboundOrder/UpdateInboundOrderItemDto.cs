namespace wm_be.DTOs.InboundOrder
{
    public class UpdateInboundOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; } // ID của sản phẩm (chọn từ quản lý sản phẩm)
        public int Quantity { get; set; } // Số lượng nhập
        public decimal UnitPrice { get; set; } // Giá đơn vị của sản phẩm
        public string BatchNumber { get; set; } // Số lô (nếu có)
        public Int64 ExpiryDate { get; set; } // Ngày hết hạn của sản phẩm (nullable nếu không có)

    }
}
