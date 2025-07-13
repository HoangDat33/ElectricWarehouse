namespace wm_be.DTOs.OutboundOrder
{
    public class CreateOutboundOrderItemDto
    {
        public Guid OutboundOrderId { get; set; }
        public string ProductSerialNumber { get; set; } 
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } // Số lượng nhập
    }

    public class CreateOutboundOrderItemFromFileDto
    {
        public string ProductSerialNumber { get; set; } // ID của sản phẩm (chọn từ quản lý sản phẩm)
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } // Số lượng nhập
    }

    public class CreateOutboundOrderItemWithFileDto
    {
        public Guid OutboundOrderId { get; set; }
        public IFormFile FileItem { get; set; }
    }
}
