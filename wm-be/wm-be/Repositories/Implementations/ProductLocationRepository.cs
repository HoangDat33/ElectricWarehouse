using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using wm_be.Databases.Models;
using wm_be.DTOs.ProductLocation;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class ProductLocationRepository : BaseRepository, IProductLocationRepository
    {
        public ProductLocationRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<ProductLocationDto?> CreateAsync(CreateProductLocationRequestDto productDto)
        {
            // Validate ProductId and ZoneId existence
            var productExists = await _context.Products.AnyAsync(p => p.Id == productDto.ProductId);
            if (!productExists)
            {
                return null;
            }

            var zoneExists = await _context.Zones.AnyAsync(z => z.Id == productDto.ZoneId);
            if (!zoneExists)
            {
                return null;
            }

            var productLocation = _mapper.Map<ProductLocation>(productDto);
            productLocation.Id = Guid.NewGuid();
            productLocation.UpdateAt = DateTime.Now;

            _context.ProductLocations.Add(productLocation);
            await _context.SaveChangesAsync();
            var productLocationnew = GetByIdAsync(productLocation.Id);
            return await productLocationnew;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var productLocation = await _context.ProductLocations.FindAsync(id);
            if (productLocation == null)
            {
                return false;
            }

            _context.ProductLocations.Remove(productLocation);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProductLocationDto>> GetAllAsync()
        {
            var productLocations = await _context.ProductLocations
                .Include(pl => pl.Product)
                .Include(pl => pl.Zone)
                .ToListAsync();

            return _mapper.Map<List<ProductLocationDto>>(productLocations);
        }

        public async Task<ProductLocationDto?> GetByIdAsync(Guid id)
        {
            var productLocation = await _context.ProductLocations
                .Include(pl => pl.Product)
                .Include(pl => pl.Zone)
                .FirstOrDefaultAsync(pl => pl.Id == id);

            return productLocation == null ? null : _mapper.Map<ProductLocationDto>(productLocation);
        }

        public async Task<ProductLocationDto?> UpdateAsync(UpdateProductLocationRequestDto productDto)
        {
            var existingProductLocation = await _context.ProductLocations
                .Include(pl => pl.Product)
                .Include(pl => pl.Zone)
                .FirstOrDefaultAsync(pl => pl.Id == productDto.Id);
            if (existingProductLocation == null)
            {
                return null;
            }

            // Validate ProductId and ZoneId existence
            var productExists = await _context.Products.AnyAsync(p => p.Id == productDto.ProductId);
            if (!productExists)
            {
                return null;
            }

            var zoneExists = await _context.Zones.AnyAsync(z => z.Id == productDto.ZoneId);
            if (!zoneExists)
            {
                return null;
            }

            _mapper.Map(productDto, existingProductLocation);
            existingProductLocation.UpdateAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return _mapper.Map<ProductLocationDto>(existingProductLocation);
        }
    }
}