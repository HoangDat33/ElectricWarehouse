using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wm_be.Databases.Models
{
    [Table("ProductLocations")]
    public class ProductLocation
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set; } // Foreign key to Product
        public Guid ZoneId { get; set; } // Foreign key to Zone
        public int Quantity { get; set; } // Số lượng hàng hóa tại vị trí này
        [ForeignKey("ProductId")]
        public Product Product { get; set; } // Navigation property to Product
        [ForeignKey("ZoneId")]
        public Zone Zone { get; set; } // Navigation property to Zone

        public DateTime UpdateAt { get; set; } = DateTime.Now; // Ngày cập nhật vị trí hàng hóa
    }
}
