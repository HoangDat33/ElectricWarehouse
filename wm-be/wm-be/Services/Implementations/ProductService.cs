using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Product;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repo, IMapper mapper)
        {
            _mapper = mapper;
            _productRepository = repo;
        }
        public async Task<Product?> CreateAsync(Product product)
        {
            return await _productRepository.CreateAsync(product);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _productRepository.DeleteAsync(id);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<bool> ProductExists(Guid id)
        {
            return await _productRepository.ProductExists(id);
        }

        public async Task<Product?> UpdateAsync(Guid id, ProductDto productDto)
        {
            return await _productRepository.UpdateAsync(id, productDto);
        }
    }
}
