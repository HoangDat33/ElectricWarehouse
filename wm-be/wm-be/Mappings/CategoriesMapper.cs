using wm_be.Databases.Models;
using wm_be.DTOs.Category;

namespace wm_be.Mappings
{
    public static class CategoriesMapper
    {
        public static Category ToCategoryFromCreateDto(this CreateCategoryRequestDto categoryDto)
        {
            return new Category
            {
                Name = categoryDto.Name,
                Reason = categoryDto.Reason,
                IsApproved = categoryDto.IsApproved,
                Status = categoryDto.Status
            };
        }
    }
}
