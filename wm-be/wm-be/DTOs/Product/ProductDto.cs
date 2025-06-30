using System.ComponentModel.DataAnnotations.Schema;
using wm_be.DTOs.Category;

namespace wm_be.DTOs.Product
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string SKU { get; set; } // Mã sản phẩm duy nhất (SKU - Stock Keeping Unit)
        public string Name { get; set; }
        public string Description { get; set; } // Mô tả sản phẩm
        public decimal Price { get; set; } // Giá sản phẩm, có thể là giá bán lẻ hoặc giá nhập kho
        public Guid CategoryId { get; set; }
        public CategoryDto Category { get; set; } // Danh mục sản phẩm
        public string Unit { get; set; } // Đơn vị tính (ví dụ: cái, hộp, kg)
        public string Barcode { get; set; } // Mã vạch sản phẩm
        public bool BatchTracking { get; set; } // Có theo dõi lô hàng hay không
        public DateTime? ExpiryDate { get; set; } // Ngày hết hạn, nullable nếu không có hạn dùng
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
