using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class OutboundOrderItemRepository : BaseRepository, IOutboundOrderItemRepository
    {
        public OutboundOrderItemRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<OutboundOrderItem> CreateAsync(CreateOutboundOrderItemDto dto)
        {
            var product = _context.Products.FindAsync(dto.ProductId);
            var inboundItem = new OutboundOrderItem
            {
                OutboundOrderId = dto.OutboundOrderId,
                ProductId = dto.ProductId,
                ProductInfoJson = JsonSerializer.Serialize(product),
                ZoneId = dto.ZoneId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                BatchNumber = dto.BatchNumber,
            };

            await _context.OutboundOrderItems.AddAsync(inboundItem);
            await _context.SaveChangesAsync();

            return inboundItem;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var inboundItem = await _context.OutboundOrderItems.FindAsync(id);

            if (inboundItem == null)
            {
                return false;
            }

            _context.OutboundOrderItems.Remove(inboundItem);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<OutboundOrderItem>> GetAllAsync()
        {
            return await _context.OutboundOrderItems.Include(i => i.OutboundOrder).ToListAsync();
        }

        public async Task<OutboundOrderItem> GetByIdAsync(Guid id)
        {
            return await _context.OutboundOrderItems.Include(i => i.OutboundOrder).FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<bool> UpdateAsync(UpdateOutboundOrderItemDto dto)
        {
            var outboundOrderItem = await _context.OutboundOrderItems.FindAsync(dto.Id);

            if (outboundOrderItem == null)
            {
                return false;
            }

            outboundOrderItem.ProductId = dto.ProductId;
            outboundOrderItem.Quantity = dto.Quantity;
            outboundOrderItem.UnitPrice = dto.UnitPrice;
            outboundOrderItem.BatchNumber = dto.BatchNumber;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
