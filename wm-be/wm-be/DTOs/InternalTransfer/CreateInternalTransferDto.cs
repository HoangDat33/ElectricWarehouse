using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.InternalTransfer
{
    public class CreateInternalTransferDto
    {
        public string Code { get; set; } // Mã chuyển nội bộ, có thể là mã tự sinh hoặc do người dùng nhập
        public TransferStatus Status { get; set; }
        public DateTime TransferDate { get; set; } = DateTime.Now; // Ngày chuyển
        public string Note { get; set; } // Ghi chú về lý do chuyển
        public Guid CreatedByID { get; set; } // ID người tạo phiếu chuyển
        public Guid? ApprovedBy { get; set; } // ID người duyệt phiếu chuyển, nullable nếu chưa duyệt
        public DateTime? ApprovedAt { get; set; } // Ngày duyệt, nullable nếu chưa duyệt
        public string ProductSerialNumber { get; set; }
        public Guid FormZoneID { get; set; }
        public Guid ToZoneID { get; set; }
        public string ItemNote { get; set; }
        public TransferStatus ItemStatus { get; set; }
        public int Quantity { get; set; }
    }
}
