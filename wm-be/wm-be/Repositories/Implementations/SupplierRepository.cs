using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Suppliers;

namespace wm_be.Repositories.Implementations
{
    public class SupplierRepository : BaseRepository, ISupplierRepository
    {
        public SupplierRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<Supplier> CreateAsync(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var supplier = await GetByIdAsync(id);
            if (supplier == null) return false;
            supplier.DeletedAt = DateTime.Now;
            _context.Suppliers.Update(supplier);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .Where(s => s.DeletedAt == null)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(Guid id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);
        }

        public async Task<bool> UpdateAsync(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
