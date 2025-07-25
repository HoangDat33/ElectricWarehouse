using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    [Table("InternalTransferItems")]
    public class InternalTransferItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid InternalTransferId { get; set; } // Foreign key to InternalTransfer
        [ForeignKey("InternalTransferId")]
        public InternalTransfer InternalTransfer { get; set; } // Navigation property to InternalTransfer
        public Guid ProductID { get; set; } // Foreign key to Product
        public Guid FormZoneID { get; set; } // Foreign key to Zone
        public Guid ToZoneID { get; set; } // Foreign key to Zone
        public string ItemNote { get; set; } // Note cho từng item
        public TransferStatus Status { get; set; }
        public int Quantity { get; set; } // Số lượng hàng hóa chuyển
    }
}
