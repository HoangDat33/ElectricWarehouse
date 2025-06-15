using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public int Quantity { get; set; } // Số lượng hàng hóa chuyển
        public string Batch { get; set; } // Lô hàng (nếu có)

    }
}
