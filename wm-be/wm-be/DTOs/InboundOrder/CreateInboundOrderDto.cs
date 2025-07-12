using wm_be.Constants;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.InboundOrder
{
    public class CreateInboundOrderDto
    {
        public string Code { get; set; } 
        public Guid SupplierId { get; set; }
        public double TotalAmount { get; set; } // Tổng giá trị đơn hàng
        public Int64 ExpectedDate { get; set; } // Ngày dự kiến nhập hàng
        public Int64 ReceivedDate { get; set; } // Ngày nhận hàng thực tế (nullable nếu chưa nhận)
        public string Note { get; set; } // Ghi chú cho đơn nhập kho
        public TransferStatus Status { get; set; } // Trạng thái của phiếu nhập (ví dụ: Pending, Received)
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; } // ID người duyệt đơn, nullable nếu chưa duyệt
        public string ProductSerialNumber { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateInboundOrderWithFileDto
    {
        public string Code { get; set; }
        public Guid SupplierId { get; set; } // Nhà cung cấp
        public double TotalAmount { get; set; } // Tổng giá trị đơn hàng
        public Int64 ExpectedDate { get; set; } // Ngày dự kiến nhập hàng
        public Int64 ReceivedDate { get; set; } // Ngày nhận hàng thực tế (nullable nếu chưa nhận)
        public string Note { get; set; } // Ghi chú cho đơn nhập kho
        public TransferStatus Status { get; set; } // Trạng thái của phiếu nhập (ví dụ: Pending, Received)
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; } // ID người duyệt đơn, nullable nếu chưa duyệt
        public IFormFile FileItem { get; set; }
    }
}
