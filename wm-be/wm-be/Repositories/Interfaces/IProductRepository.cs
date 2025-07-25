using wm_be.Databases.Models;
using wm_be.DTOs.Product;

namespace wm_be.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IQueryable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<Product?> CreateAsync(CreateProductRequestDto product);
        Task<ProductDto?> UpdateAsync(UpdateProductRequestDto productDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ProductExists(Guid id);
    }
}
