using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.InternalTransfer;
using wm_be.Repositories.Interfaces;
using wm_be.Services.InternalTransfers;

namespace wm_be.Repositories.Implementations
{
    public class InternalTransferRepository : BaseRepository, IInternalTransferRepository
    {
        public InternalTransferRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<InternalTransfer> CreateAsync(CreateInternalTransferDto dto)
        {
            var transfer = new InternalTransfer
            {
                Id = Guid.NewGuid(),
                Code = dto.Code,
                Status = dto.Status,
                TransferDate = dto.TransferDate,
                CreatedByID = dto.CreatedByID,
                ApprovedBy = dto.ApprovedBy,
                ApprovedAt = dto.ApprovedAt,
                Note = dto.Note,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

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

        public Task<IQueryable<InternalTransfer>> GetAllAsync()
        {
            IQueryable<InternalTransfer> query = _context.InternalTransfers
                .Include(t => t.InternalTransferItems);

            return Task.FromResult(query);
        }

        public async Task<InternalTransfer?> GetByIdAsync(Guid id)
        {
            return await _context.InternalTransfers
                .Include(t => t.InternalTransferItems)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<InternalTransfer?> UpdateAsync(UpdateInternalTransferDto dto)
        {
            var existing = await _context.InternalTransfers
                                         .Include(t => t.InternalTransferItems)
                                         .FirstOrDefaultAsync(t => t.Id == dto.Id);

            if (existing == null) return null;

            existing.Code = dto.Code;
            existing.Status = dto.Status;
            existing.TransferDate = dto.TransferDate;
            existing.Note = dto.Note;
            existing.UpdatedAt = DateTime.Now;
            existing.ApprovedAt = dto.ApprovedAt;
            existing.ApprovedBy = dto.ApprovedBy;

            await _context.SaveChangesAsync();
            return existing;
        }

    }
}
