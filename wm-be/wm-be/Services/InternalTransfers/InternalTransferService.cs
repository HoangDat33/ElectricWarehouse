using System;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;

namespace wm_be.Services.InternalTransfers
{
    public class InternalTransferService : IInternalTransferService
    {
        private readonly WarehouseManagementDbContext _context;

        public InternalTransferService(WarehouseManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InternalTransfer>> GetAllAsync()
        {
            Console.WriteLine("GET CUSTOMER: .....");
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

        public async Task<InternalTransfer> CreateAsync(InternalTransfer transfer)
        {
            _context.InternalTransfers.Add(transfer);
            await _context.SaveChangesAsync();
            return transfer;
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

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _context.InternalTransfers.FindAsync(id);
            if (existing == null) return false;

            _context.InternalTransfers.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
