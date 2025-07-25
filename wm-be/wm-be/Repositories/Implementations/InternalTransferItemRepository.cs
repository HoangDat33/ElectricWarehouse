using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class InternalTransferItemRepository : BaseRepository, IInternalTransferItemRepository
    {
        public InternalTransferItemRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<InternalTransferItem> CreateAsync(InternalTransferItem item)
        {
            _context.InternalTransferItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _context.InternalTransferItems.FindAsync(id);
            if (existing == null) return false;

            _context.InternalTransferItems.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<InternalTransferItem>> GetAllAsync()
        {
            return await _context.InternalTransferItems.ToListAsync();
        }

        public async Task<InternalTransferItem?> GetByIdAsync(Guid id)
        {
            return await _context.InternalTransferItems
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public async Task<IEnumerable<InternalTransferItem>> GetByTransferIdAsync(Guid transferId)
        {
            return await _context.InternalTransferItems
                 .Where(item => item.InternalTransferId == transferId)
                 .ToListAsync();
        }

        public async Task<InternalTransferItem?> UpdateAsync(Guid id, InternalTransferItem updated)
        {
            var existing = await _context.InternalTransferItems.FindAsync(id);
            if (existing == null) return null;

            existing.ProductID = updated.ProductID;
            existing.FormZoneID = updated.FormZoneID;
            existing.ToZoneID = updated.ToZoneID;
            existing.Quantity = updated.Quantity;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
