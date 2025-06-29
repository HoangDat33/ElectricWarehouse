using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Phiếu xuất kho – ghi lại việc giao hàng cho khách từ kho. Có chứa danh sách OutboundOrderItem.

    [Table("OutboundOrders")]
    public class OutboundOrder
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string Code { get; set; } // Mã phiếu xuất kho
        public TransferStatus Status { get; set; } // Trạng thái phiếu xuất (chờ xử lý, đã giao, hủy...)
        public double TotalAmount { get; set; } // Tổng giá trị đơn hàng
        public string ShippingAddress { get; set; } // Địa chỉ giao hàng
        public DateTime? ShippedDate { get; set; } // Ngày giao hàng, nullable nếu chưa giao
        public string Note { get; set; } // Ghi chú về đơn hàng
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; } // ID người duyệt đơn, nullable nếu chưa duyệt
        public DateTime? ApprovedAt { get; set; } // Ngày duyệt đơn, nullable nếu chưa duyệt
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<OutboundOrderItem> OutboundOrderItems { get; set; } // Danh sách sản phẩm trong phiếu xuất kho
    }
}
