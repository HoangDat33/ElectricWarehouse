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

        public async Task<Category?> CreateAsync(CreateCategoryRequestDto category)
        {
            var newCategory = _mapper.Map<Category>(category);
            newCategory.Id = Guid.NewGuid();
            newCategory.CreatedAt = DateTime.Now;
            newCategory.UpdatedAt = DateTime.Now;

            if (category.ParentId.HasValue)
            {
                var parentExists = await _context.Categories.AnyAsync(c => c.Id == category.ParentId);
                if (!parentExists)
                    return null;
            }

            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();

            return newCategory;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return false;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _context.Categories
                .ToListAsync();

            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto?> UpdateAsync(Guid id, CreateCategoryRequestDto categoriesDto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return null;

            if (categoriesDto.ParentId.HasValue)
            {
                var parentExists = await _context.Categories.AnyAsync(c => c.Id == categoriesDto.ParentId);
                if (!parentExists || categoriesDto.ParentId == id)
                    return null;
            }

            _mapper.Map(categoriesDto, category);
            category.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(category);
        }
    }
}