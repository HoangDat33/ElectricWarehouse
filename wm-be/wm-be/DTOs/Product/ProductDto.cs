using System.ComponentModel.DataAnnotations.Schema;

namespace wm_be.DTOs.Product
{
    public class ProductDto
    {
        public string SKU { get; set; } // Mã sản phẩm duy nhất (SKU - Stock Keeping Unit)
        public string Name { get; set; }
        public string Description { get; set; } // Mô tả sản phẩm
        public Guid CategoryId { get; set; }
        public string Unit { get; set; } // Đơn vị tính (ví dụ: cái, hộp, kg)
        public string Barcode { get; set; } // Mã vạch sản phẩm
        public bool BatchTracking { get; set; } // Có theo dõi lô hàng hay không
        public DateTime? ExpiryDate { get; set; } // Ngày hết hạn, nullable nếu không có hạn dùng
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
