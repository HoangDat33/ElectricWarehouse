using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Product;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly WarehouseManagementDbContext _context;
        public ProductRepository(WarehouseManagementDbContext context)
        {
            _context = context;
        }
        public async Task<Product?> CreateAsync(Product product)
        {
            product.Id = Guid.NewGuid();
            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;

            _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return false;
            }
            product.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> ProductExists(Guid id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id && p.DeletedAt == null);
        }

        public async Task<Product?> UpdateAsync(Guid id, ProductDto productDto)
        {
            var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.Name = productDto.Name;
            existingProduct.TempMin = productDto.TempMin;
            existingProduct.TempMax = productDto.TempMax;
            existingProduct.Image = productDto.Image;
            existingProduct.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return existingProduct;
        }
    }
}
