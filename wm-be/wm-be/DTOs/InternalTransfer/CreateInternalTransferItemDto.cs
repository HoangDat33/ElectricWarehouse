using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.InternalTransfer
{
    public class CreateInternalTransferItemDto
    {
        public Guid InternalTransferId { get; set; }
        public string ProductSerialNumber { get; set; }
        public Guid FormZoneID { get; set; }
        public Guid ToZoneID { get; set; }
        public string ItemNote { get; set; }
        public TransferStatus Status { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateInternalTransferItemFromFileDto
    {
        public string ProductSerialNumber { get; set; }
        public Guid FormZoneID { get; set; }
        public Guid ToZoneID { get; set; }
        public string ItemNote { get; set; }
        public TransferStatus Status { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateInternalTransferItemWithFileDto
    {
        public Guid InternalTransferId { get; set; }
        public IFormFile FileItem { get; set; }
    }
}
