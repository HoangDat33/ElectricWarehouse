using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Lưu thông tin nhà cung cấp. Dùng trong phiếu nhập kho (InboundOrder).
    [Table("Suppliers")]
    public class Supplier
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; } // Người liên hệ chính
        public string? Note { get; set; } 
        public string TaxCode { get; set; }
        public bool IsApproved { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
