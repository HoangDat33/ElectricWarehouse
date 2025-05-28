using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    // Quản lý danh mục sản phẩm(vd: Dược phẩm, Thực phẩm, Vật tư y tế). Phục vụ việc phân loại khi tạo sản phẩm.

    [Table("Categories")]
    public class Category
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Reason { get; set; }
        public bool IsApproved { get; set; }
        public RecordStatus Status { get; set; }
        public Guid CreatedById { get; set; }
        public Guid UpdatedById { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable
    }

}
