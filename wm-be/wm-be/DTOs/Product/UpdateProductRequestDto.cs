using wm_be.DTOs.Category;

namespace wm_be.DTOs.Product
{
    public class UpdateProductRequestDto
    {
        public Guid Id { get; set; }
        public string SerialNumber { get; set; } // Số seri của sản phẩm, nếu có
        public string SKU { get; set; } // Mã sản phẩm duy nhất (SKU - Stock Keeping Unit)
        public string Name { get; set; }
        public string Description { get; set; } // Mô tả sản phẩm
        public decimal Price { get; set; } // Giá sản phẩm, có thể là giá bán lẻ hoặc giá nhập kho
        public Guid CategoryId { get; set; }
        public string Unit { get; set; } // Đơn vị tính (ví dụ: cái, hộp, kg)
        public string Barcode { get; set; } // Mã vạch sản phẩm
        public int Status { get; set; } // Trạng thái sản phẩm (ví dụ: 0 - không hoạt động, 1 - hoạt động, 2 - tạm dừng)
        public bool BatchTracking { get; set; } // Có theo dõi lô hàng hay không
        public DateTime? WarrantyPeriod { get; set; }
    }
}
