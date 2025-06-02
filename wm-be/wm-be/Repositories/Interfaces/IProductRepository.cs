using wm_be.Databases.Models;
using wm_be.DTOs.Product;

namespace wm_be.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task<Product?> CreateAsync(Product product);
        Task<Product?> UpdateAsync(Guid id, ProductDto productDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ProductExists(Guid id);
    }
}
