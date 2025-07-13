using static wm_be.Databases.Models.Enums;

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

    public class CreateInboundOrderItemWithFileDto
    {
        public Guid InboundOrderId { get; set; }
        public IFormFile FileItem { get; set; }
    }
}
