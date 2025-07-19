using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;
using wm_be.Services.InternalTransfers;

namespace wm_be.Repositories.Implementations
{
    public class InternalTransferRepository : BaseRepository, IInternalTransferRepository
    {
        public InternalTransferRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<InternalTransfer> CreateAsync(InternalTransfer transfer)
        {
            _context.InternalTransfers.Add(transfer);
            await _context.SaveChangesAsync();
            return transfer;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _context.InternalTransfers.FindAsync(id);
            if (existing == null) return false;

            _context.InternalTransfers.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<InternalTransfer>> GetAllAsync()
        {
            return await _context.InternalTransfers
                .Include(t => t.InternalTransferItems)
                .ToListAsync();
        }

        public async Task<InternalTransfer?> GetByIdAsync(Guid id)
        {
            return await _context.InternalTransfers
                .Include(t => t.InternalTransferItems)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<InternalTransfer?> UpdateAsync(Guid id, InternalTransfer updated)
        {
            var existing = await _context.InternalTransfers.Include(t => t.InternalTransferItems)
                                                           .FirstOrDefaultAsync(t => t.Id == id);
            if (existing == null) return null;

            // Update scalar fields
            existing.Code = updated.Code;
            existing.Status = updated.Status;
            existing.TransferDate = updated.TransferDate;
            existing.Note = updated.Note;
            existing.UpdatedAt = DateTime.Now;
            existing.ApprovedAt = updated.ApprovedAt;
            existing.ApprovedBy = updated.ApprovedBy;

            // Optional: handle InternalTransferItems update logic

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
