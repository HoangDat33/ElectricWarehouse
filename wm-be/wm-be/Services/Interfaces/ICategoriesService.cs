using wm_be.Databases.Models;
using wm_be.DTOs.Category;

namespace wm_be.Services.Interfaces
{
    public interface ICategoriesService
    {
        Task<IQueryable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(Guid id);
        Task<Category?> CreateAsync(CreateCategoryRequestDto category);
        Task<CategoryDto?> UpdateAsync(UpdateCategoryRequestDto categoriesDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
