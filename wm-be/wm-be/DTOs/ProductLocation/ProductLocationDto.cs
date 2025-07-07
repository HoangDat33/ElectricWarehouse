using wm_be.DTOs.Product;
using wm_be.DTOs.Zone;

namespace wm_be.DTOs.ProductLocation
{
    public class ProductLocationDto
    {
        public Guid Id { get; set; } // Mã vị trí hàng hóa
        public Guid ProductId { get; set; } // Foreign key to Product
        public Guid ZoneId { get; set; } // Foreign key to Zone
        public ProductDto Product { get; set; } // Navigation property to Product
        public DateTime UpdateAt { get; set; } = DateTime.Now; // Ngày cập nhật vị trí hàng hóa
        public ZoneDto Zone { get; set; } // Navigation property to Zone
    }
}
