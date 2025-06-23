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

        public async Task<Category?> CreateAsync(CreateCategoryRequestDto category)
        {
            return await _repo.CreateAsync(category);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public Task<CategoryDto?> UpdateAsync(Guid id, CreateCategoryRequestDto categoriesDto)
        {
            return _repo.UpdateAsync(id, categoriesDto);
        }
    }
}
