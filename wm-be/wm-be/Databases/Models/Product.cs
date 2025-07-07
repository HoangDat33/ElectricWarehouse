using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    // Quản lý sản phẩm (tên, ảnh, nhiệt độ bảo quản, danh mục). Không chứa số lượng cụ thể.
    [Table("Products")]
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string SerialNumber { get; set; }
        public string SKU { get; set; } // Mã sản phẩm duy nhất (SKU - Stock Keeping Unit)
        public string Name { get; set; }
        public string Description { get; set; } // Mô tả sản phẩm
        public decimal Price { get; set; } // Giá sản phẩm, có thể là giá bán lẻ hoặc giá nhập kho
        public Guid CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; } // Danh mục sản phẩm
        public string Unit { get; set; } // Đơn vị tính (ví dụ: cái, hộp, kg)
        public string Barcode { get; set; } // Mã vạch sản phẩm
        public int Status { get; set; }
        public bool BatchTracking { get; set; } // Có theo dõi lô hàng hay không
        public DateTime? ExpiryDate { get; set; } // Ngày hết hạn, nullable nếu không có hạn dùng
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
