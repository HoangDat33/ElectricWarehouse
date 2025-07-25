using wm_be.Databases.Models;
using wm_be.DTOs.Product;

namespace wm_be.Services.Interfaces
{
    public interface IProductService
    {
        Task<IQueryable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<Product?> CreateAsync(CreateProductRequestDto productDto);
        Task<ProductDto?> UpdateAsync(UpdateProductRequestDto productDto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ProductExists(Guid id);
    }
}
