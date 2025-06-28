using wm_be.Databases.Models;
using wm_be.DTOs.Product;

namespace wm_be.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<Product?> CreateAsync(CreateProductRequestDto product);
        Task<ProductDto?> UpdateAsync(Guid id, CreateProductRequestDto productDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ProductExists(Guid id);
    }
}
