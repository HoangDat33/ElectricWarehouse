using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Đại diện cho một lô hàng của sản phẩm cụ thể, có hạn sử dụng.Ví dụ: “Paracetamol hạn 12/2025”.
    [Table("Items")]
    public class Item
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set; }
        public DateTime ExpiredDate { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
