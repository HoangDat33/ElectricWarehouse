-using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wm_be.Databases.Models
{
    // Quản lý sản phẩm (tên, ảnh, nhiệt độ bảo quản, danh mục). Không chứa số lượng cụ thể.
    [Table("Products")]
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; }

        public Guid CategoryId { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public string Image { get; set; } // comma-separated or JSON

        public Guid CreatedById { get; set; }
        public Guid UpdatedById { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }
}
