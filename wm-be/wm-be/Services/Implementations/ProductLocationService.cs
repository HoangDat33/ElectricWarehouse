using wm_be.Databases.Models;
using wm_be.DTOs.ProductLocation;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class ProductLocationService : IProductLocationService
    {
        private readonly IProductLocationRepository _repo;

        public ProductLocationService(IProductLocationRepository repo)
        {
            _repo = repo;
        }
        public async Task<ProductLocationDto?> CreateAsync(CreateProductLocationRequestDto productDto)
        {
            return await _repo.CreateAsync(productDto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<List<ProductLocationDto>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<ProductLocationDto?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<ProductLocationDto?> UpdateAsync(Guid id, CreateProductLocationRequestDto productDto)
        {
            return await _repo.UpdateAsync(id, productDto);
        }
    }
}
