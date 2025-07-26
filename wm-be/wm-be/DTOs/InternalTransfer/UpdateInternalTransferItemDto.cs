using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.InternalTransfer
{
    public class UpdateInternalTransferItemDto
    {
        public Guid Id { get; set; }
        public string ProductSerialNumber { get; set; } // Foreign key to Product
        public Guid FormZoneID { get; set; } // Foreign key to Zone
        public Guid ToZoneID { get; set; } // Foreign key to Zone
        public string ItemNote { get; set; } // Note cho từng item
        public TransferStatus Status { get; set; }
        public int Quantity { get; set; } // Số lượng hàng hóa chuyển
    }
}
