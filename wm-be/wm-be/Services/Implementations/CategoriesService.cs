using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Category;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository _repo;
        private readonly IMapper _mapper;

        public CategoriesService(ICategoriesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<bool> CategoryExists(Guid id)
        {
            return await _repo.CategoryExists(id);
        }

        public async Task<Category?> CreateAsync(Category category)
        {
            return await _repo.CreateAsync(category);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Category?> UpdateAsync(Guid id, CategoryDto categoriesDto)
        {
            return await _repo.UpdateAsync(id, categoriesDto);
        }
    }
}
