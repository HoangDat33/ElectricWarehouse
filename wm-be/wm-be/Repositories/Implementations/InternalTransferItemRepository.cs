using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.InternalTransfer;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class InternalTransferItemRepository : BaseRepository, IInternalTransferItemRepository
    {
        public InternalTransferItemRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<InternalTransferItem> CreateAsync(CreateInternalTransferItemDto dto)
        {
            var product = await _context.Products.Where(p => p.SerialNumber == dto.ProductSerialNumber).FirstOrDefaultAsync();
            var item = new InternalTransferItem
            {
                InternalTransferId = dto.InternalTransferId,
                ProductID = product.Id,
                FormZoneID = dto.FormZoneID,
                ToZoneID = dto.ToZoneID,
                ItemNote = dto.ItemNote,
                Status = dto.Status,
                Quantity = dto.Quantity
            };

            _context.InternalTransferItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> CreateFileAsync(List<CreateInternalTransferItemFromFileDto> dtos, Guid interalTransferId)
        {
            var items = new List<InternalTransferItem>();

            foreach (var dto in dtos)
            {
                var item = new InternalTransferItem
                {
                    Id = Guid.NewGuid(),
                    InternalTransferId = interalTransferId,
                    ProductID = await GetProductIdBySerialNumberAsync(dto.ProductSerialNumber), // bạn cần có hàm tra serial number
                    FormZoneID = dto.FormZoneID,
                    ToZoneID = dto.ToZoneID,
                    ItemNote = dto.ItemNote,
                    Status = dto.Status,
                    Quantity = dto.Quantity
                };

                items.Add(item);
            }

            _context.InternalTransferItems.AddRange(items);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        private async Task<Guid> GetProductIdBySerialNumberAsync(string serial)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.SerialNumber == serial);
            if (product == null)
            {
                throw new Exception($"Không tìm thấy sản phẩm với Serial: {serial}");
            }
            return product.Id;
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

        public async Task<InternalTransferItem?> UpdateAsync(UpdateInternalTransferItemDto dto)
        {
            var existing = await _context.InternalTransferItems.FindAsync(dto.Id);
            if (existing == null) return null;

            var product = await _context.Products.Where(p => p.SerialNumber == dto.ProductSerialNumber).FirstOrDefaultAsync();
            existing.ProductID = product.Id;
            existing.FormZoneID = dto.FormZoneID;
            existing.ToZoneID = dto.ToZoneID;
            existing.ItemNote = dto.ItemNote;
            existing.Status = dto.Status;
            existing.Quantity = dto.Quantity;

            await _context.SaveChangesAsync();
            return existing;
        }

    }
}
