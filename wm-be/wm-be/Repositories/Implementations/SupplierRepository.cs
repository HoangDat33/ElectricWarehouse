using wm_be.Databases;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using wm_be.Repositories.Implementations;

namespace wm_be.Repositories.Implementations
{
    public class SupplierRepository : BaseRepository, ISupplierRepository
    {
        public SupplierRepository(WarehouseManagementDbContext context) : base(context)
        {
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await context.Suppliers
                .Where(s => s.DeletedAt == null)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(Guid id)
        {
            return await context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);
        }

        public async Task<Supplier> CreateAsync(Supplier supplier)
        {
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();
            return supplier;
        }

        public async Task<bool> UpdateAsync(Supplier supplier)
        {
            context.Suppliers.Update(supplier);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var supplier = await GetByIdAsync(id);
            if (supplier == null) return false;
            supplier.DeletedAt = DateTime.Now;
            context.Suppliers.Update(supplier);
            return await context.SaveChangesAsync() > 0;
        }
    }
}
