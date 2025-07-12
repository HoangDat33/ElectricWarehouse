namespace wm_be.DTOs.InboundOrder
{
    public class CreateInboundOrderItemDto
    {
        public Guid InboundOrderId { get; set; }
        public string ProductSerialNumber { get; set; } // ID của sản phẩm (chọn từ quản lý sản phẩm)
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } // Số lượng nhập
    }

    public class CreateInboundOrderItemFromFileDto
    {
        public string ProductSerialNumber { get; set; } // ID của sản phẩm (chọn từ quản lý sản phẩm)
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } // Số lượng nhập
    }
}
