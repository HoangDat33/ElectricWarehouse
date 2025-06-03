using wm_be.Databases.Models;
using wm_be.DTOs.Category;

namespace wm_be.Repositories.Interfaces
{
    public interface ICategoriesRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(Guid id);
        Task<Category?> CreateAsync(Category category);
        Task<Category?> UpdateAsync(Guid id, CategoryDto categoriesDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> CategoryExists(Guid id);
    }
}
