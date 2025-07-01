namespace wm_be.DTOs.Category
{
    public class UpdateCategoryRequestDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? ParentId { get; set; } // Mã danh mục cha, nếu có
        public string Description { get; set; }
    }
}
