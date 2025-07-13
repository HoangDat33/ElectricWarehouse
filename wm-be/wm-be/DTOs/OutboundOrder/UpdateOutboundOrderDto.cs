using wm_be.Constants;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.OutboundOrder
{
    public class UpdateOutboundOrderDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid CustomerId { get; set; }
        public double TotalAmount { get; set; } // Tổng giá trị đơn hàng
        public string ShippingAddress { get; set; } // Địa chỉ giao hàng
        public Int64 ShippedDate { get; set; } // Ngày giao hàng, nullable nếu chưa giao
        public string Note { get; set; } // Ghi chú về đơn hàng
        public TransferStatus Status { get; set; } // Trạng thái của phiếu nhập (ví dụ: Pending, Received
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; } // ID người duyệt đơn, nullable nếu chưa duyệt
    }
}
