using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using wm_be.Databases.Models;
using wm_be.DTOs.Product;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly WarehouseManagementDbContext _context;
        private readonly IMapper _mapper;

        public ProductRepository(WarehouseManagementDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Product?> CreateAsync(CreateProductRequestDto productDto)
        {
            // Kiểm tra SKU đã tồn tại chưa
            if (await _context.Products.AnyAsync(p => p.SKU == productDto.SKU && p.DeletedAt == null))
            {
                return null; // SKU đã tồn tại
            }

            var product = _mapper.Map<Product>(productDto);
            product.Id = Guid.NewGuid();
            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.DeletedAt == null)
                .ToListAsync();

            return _mapper.Map<List<ProductDto>>(products);
        }

        public async Task<ProductDto?> UpdateAsync(Guid id, ProductDto productDto)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            if (product == null)
            {
                return null;
            }

            // Kiểm tra SKU có bị trùng không
            if (await _context.Products.AnyAsync(p => p.SKU == productDto.SKU && p.Id != id && p.DeletedAt == null))
            {
                return null; // SKU đã tồn tại
            }

            _mapper.Map(productDto, product);
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            if (product == null)
            {
                return false;
            }

            product.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ProductExists(Guid id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id && p.DeletedAt == null);
        }
    }
}