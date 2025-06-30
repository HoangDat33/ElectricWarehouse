using wm_be.DTOs.Product;
using wm_be.DTOs.Zone;

namespace wm_be.DTOs.ProductLocation
{
    public class ProductLocationDto
    {
        public Guid ProductId { get; set; } // Foreign key to Product
        public Guid ZoneId { get; set; } // Foreign key to Zone
        public int Quantity { get; set; } // Số lượng hàng hóa tại vị trí này
        public ProductDto Product { get; set; } // Navigation property to Product
        public DateTime UpdateAt { get; set; } = DateTime.Now; // Ngày cập nhật vị trí hàng hóa
        public ZoneDto Zone { get; set; } // Navigation property to Zone
    }
}
