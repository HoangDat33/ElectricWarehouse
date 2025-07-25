using wm_be.Databases.Models;
using wm_be.DTOs.Category;

namespace wm_be.Repositories.Interfaces
{
    public interface ICategoriesRepository
    {
        Task<IQueryable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(Guid id);
        Task<Category?> CreateAsync(CreateCategoryRequestDto category);
        Task<CategoryDto?> UpdateAsync(UpdateCategoryRequestDto categoriesDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
