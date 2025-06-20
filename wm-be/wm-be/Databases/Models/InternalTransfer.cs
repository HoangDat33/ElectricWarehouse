using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;
using System.Text.Json.Serialization;

namespace wm_be.Databases.Models
{
    // Chuyển nội bộ: di chuyển hàng giữa các zone hoặc giữa các kho. Có status (pending, approved, rejected).

    [Table("InternalTransfers")]
    public class InternalTransfer
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } // Mã chuyển nội bộ, có thể là mã tự sinh hoặc do người dùng nhập
        public TransferStatus Status { get; set; }
        public DateTime TransferDate { get; set; } = DateTime.Now; // Ngày chuyển
        public string Note { get; set; } // Ghi chú về lý do chuyển
        public Guid CreatedByID { get; set; } // ID người tạo phiếu chuyển
        public Guid? ApprovedBy { get; set; } // ID người duyệt phiếu chuyển, nullable nếu chưa duyệt
        public DateTime? ApprovedAt { get; set; } // Ngày duyệt, nullable nếu chưa duyệt
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        [JsonIgnore]
        public ICollection<InternalTransferItem> InternalTransferItems { get; set; } // Danh sách sản phẩm trong phiếu chuyển nội bộ
    }
}
