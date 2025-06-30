using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Policy;
using System.Text.Json;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class InboundOrderItemRepository : BaseRepository, IInboundOrderItemRepository
    {
        public InboundOrderItemRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto)
        {
            var product = _context.Products.FindAsync(dto.ProductId);
            var inboundItem = new InboundOrderItem
            {
                InboundOrderId = dto.InboundOrderId,
                ProductId = dto.ProductId,
                ProductInfoJson = JsonSerializer.Serialize(product),
                ZoneId = dto.ZoneId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                BatchNumber = dto.BatchNumber,
                ExpiryDate = DateTimeOffset.FromUnixTimeSeconds(dto.ExpiryDate).DateTime,
            };

            await _context.InboundOrderItems.AddAsync(inboundItem);
            await _context.SaveChangesAsync();

            return inboundItem;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var inboundItem = await _context.InboundOrderItems.FindAsync(id);

            if (inboundItem == null)
            {
                return false;
            }

            _context.InboundOrderItems.Remove(inboundItem);
            await _context.SaveChangesAsync();

            return true;
        }

        public IQueryable<InboundOrderItem> GetAllAsync()
        {
            return _context.InboundOrderItems.Include(i => i.InboundOrder);
        }

        public async Task<InboundOrderItem> GetByIdAsync(Guid id)
        {
            return await _context.InboundOrderItems.Include(i => i.InboundOrder).FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto)
        {
            var inboundOrderItem = await _context.InboundOrderItems.FindAsync(dto.Id);

            if (inboundOrderItem == null)
            {
                return false;
            }

            inboundOrderItem.ProductId = dto.ProductId;
            inboundOrderItem.Quantity = dto.Quantity;
            inboundOrderItem.UnitPrice = dto.UnitPrice;
            inboundOrderItem.BatchNumber = dto.BatchNumber;
            inboundOrderItem.ExpiryDate = DateTimeOffset.FromUnixTimeSeconds(dto.ExpiryDate).DateTime;

            await _context.SaveChangesAsync();

            return true;
        }

    }
}
