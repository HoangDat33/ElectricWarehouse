using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Category;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class CategoriesRepository : ICategoriesRepository
    {

        private readonly WarehouseManagementDbContext _context;
        private readonly IMapper _mapper;

        public CategoriesRepository(WarehouseManagementDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<bool> CategoryExists(Guid id)
        {
            return await _context.Categories
                .AnyAsync(c => c.Id == id && c.DeletedAt == null);
        }

        public Task<Category?> CreateAsync(Category category)
        {
            category.Id = Guid.NewGuid();
            category.CreatedAt = DateTime.Now;
            category.UpdatedAt = DateTime.Now;
            _context.Categories.Add(category);
            _context.SaveChangesAsync();
            return Task.FromResult(category);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return false;
            }
            
            category.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            var categories = await _context.Categories
            .Where(c => c.DeletedAt == null)
            .ToListAsync();
            return categories;
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        }

        public async Task<Category?> UpdateAsync(Guid id, CategoryDto categoriesDto)
        {
            var existingCategory = _context.Categories
                .FirstOrDefault(c => c.Id == id && c.DeletedAt == null);
            if (existingCategory == null)
            {
                return null;
            }
            existingCategory.Name = categoriesDto.Name;
            existingCategory.Reason = categoriesDto.Reason;
            existingCategory.IsApproved = categoriesDto.IsApproved;
            existingCategory.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return existingCategory;
        }
    }
}
