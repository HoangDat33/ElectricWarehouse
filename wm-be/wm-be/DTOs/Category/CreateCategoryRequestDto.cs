using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Category
{
    public class CreateCategoryRequestDto
    {
        public string Name { get; set; }
        public string Reason { get; set; }
        public bool IsApproved { get; set; }
        public RecordStatus Status { get; set; }
    }
}
