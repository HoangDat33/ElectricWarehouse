using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Category;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class CategoriesRepository : BaseRepository,ICategoriesRepository
    {
        public CategoriesRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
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
            category.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<IQueryable<CategoryDto>> GetAllAsync()
        {
            var query = _context.Categories
                .Where(p => p.DeletedAt == null)
                .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider);

            return Task.FromResult(query);
        }


        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto?> UpdateAsync(UpdateCategoryRequestDto categoriesDto)
        {
            var category = await _context.Categories.FindAsync(categoriesDto.Id);
            if (category == null)
                return null;

            if (categoriesDto.ParentId.HasValue)
            {
                var parentExists = await _context.Categories.AnyAsync(c => c.Id == categoriesDto.ParentId);
                if (!parentExists || categoriesDto.ParentId == categoriesDto.Id)
                    return null;
            }

            _mapper.Map(categoriesDto, category);
            category.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(category);
        }
    }
}