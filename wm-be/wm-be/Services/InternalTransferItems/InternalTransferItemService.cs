using System;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;

namespace wm_be.Services.InternalTransferItems
{
    public class InternalTransferItemService : IInternalTransferItemService
    {
        private readonly WarehouseManagementDbContext _context;

        public InternalTransferItemService(WarehouseManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalTransferItem>> GetAllAsync()
        {
            return await _context.InternalTransferItems.ToListAsync();
        }

        public async Task<IEnumerable<InternalTransferItem>> GetByTransferIdAsync(Guid transferId)
        {
            return await _context.InternalTransferItems
                .Where(item => item.InternalTransferId == transferId)
                .ToListAsync();
        }

        public async Task<InternalTransferItem?> GetByIdAsync(Guid id)
        {
            return await _context.InternalTransferItems
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public async Task<InternalTransferItem> CreateAsync(InternalTransferItem item)
        {
            _context.InternalTransferItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<InternalTransferItem?> UpdateAsync(Guid id, InternalTransferItem updated)
        {
            var existing = await _context.InternalTransferItems.FindAsync(id);
            if (existing == null) return null;

            existing.ProductID = updated.ProductID;
            existing.FormZoneID = updated.FormZoneID;
            existing.ToZoneID = updated.ToZoneID;
            existing.Quantity = updated.Quantity;
            existing.Batch = updated.Batch;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _context.InternalTransferItems.FindAsync(id);
            if (existing == null) return false;

            _context.InternalTransferItems.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
