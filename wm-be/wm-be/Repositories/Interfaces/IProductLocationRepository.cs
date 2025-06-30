using wm_be.DTOs.ProductLocation;
using wm_be.DTOs.Product;

namespace wm_be.Repositories.Interfaces
{
    public interface IProductLocationRepository
    {
        Task<List<ProductLocationDto>> GetAllAsync();
        Task<ProductLocationDto?> GetByIdAsync(Guid id);
        Task<ProductLocationDto?> CreateAsync(CreateProductLocationRequestDto productDto);
        Task<ProductLocationDto?> UpdateAsync(UpdateProductLocationRequestDto productDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
