using wm_be.Databases.Models;
using wm_be.DTOs.ProductLocation;

namespace wm_be.Services.Interfaces
{
    public interface IProductLocationService
    {
        Task<List<ProductLocationDto>> GetAllAsync();
        Task<ProductLocationDto?> GetByIdAsync(Guid id);
        Task<ProductLocationDto?> CreateAsync(CreateProductLocationRequestDto productDto);
        Task<ProductLocationDto?> UpdateAsync(Guid id, CreateProductLocationRequestDto productDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
