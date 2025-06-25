using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Category
{
    public class CreateCategoryRequestDto
    {
        public string Name { get; set; }
        public Guid? ParentId { get; set; } // Mã danh mục cha, nếu có
        public string Description { get; set; }
    }
}
