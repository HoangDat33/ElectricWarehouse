using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Chuyển nội bộ: di chuyển hàng giữa các zone hoặc giữa các kho. Có status (pending, approved, rejected).

    [Table("InternalTransfers")]
    public class InternalTransfer
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public TransferStatus Status { get; set; }
        public Guid SourceWarehouseId { get; set; }
        public Guid ZoneItemId { get; set; }

        public Guid ReceiverWarehouseId { get; set; }
        public Guid ReceiverZoneId { get; set; }

        public int Quantity { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
