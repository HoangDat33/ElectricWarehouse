using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Phiếu nhập kho – ghi lại việc nhập hàng từ nhà cung cấp vào một zone cụ thể.Có chứa danh sách sản phẩm + hạn dùng + số lượng.

    [Table("InboundOrders")]
    public class InboundOrder
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SupplierId { get; set; }
        public Supplier Supplier { get; set; }
        public string Code { get; set; } // Mã phiếu nhập, có thể là mã tự sinh hoặc do người dùng nhập
        public TransferStatus Status { get; set; } // Trạng thái phiếu nhập (chờ xử lý, đã nhập, hủy...)
        public double TotalAmount { get; set; } // Tổng giá trị đơn hàng
        public DateTime ExpectedDate { get; set; } // Ngày dự kiến nhập hàng
        public DateTime ReceivedDate { get; set; } // Ngày thực tế nhập hàng
        public string Note { get; set; } // Ghi chú về đơn hàng
        public Guid CreatedById { get; set; }
        public Guid? ApprovedById { get; set; } // ID người duyệt đơn, nullable nếu chưa duyệt
        public DateTime? ApprovedAt { get; set; } // Ngày duyệt đơn, nullable nếu chưa duyệt
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<InboundOrderItem> InboundOrderItems { get; set; }
    }
}
