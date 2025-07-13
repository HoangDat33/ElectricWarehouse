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
            var product = await _context.Products
               .FirstOrDefaultAsync(p => p.SerialNumber == dto.ProductSerialNumber);
            var inboundItem = new OutboundOrderItem
            {
                OutboundOrderId = dto.OutboundOrderId,
                ProductInfoJson = JsonSerializer.Serialize(product),
                ZoneId = dto.ZoneId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
            };

            await _context.OutboundOrderItems.AddAsync(inboundItem);
            await _context.SaveChangesAsync();

            return inboundItem;
        }
        public async Task<bool> CreateFileAsync(List<CreateOutboundOrderItemFromFileDto> dtoList, Guid outboundOrderId)
        {
            if (dtoList == null || !dtoList.Any())
                return false;

            var serialNumbers = dtoList.Select(d => d.ProductSerialNumber).Distinct().ToList();
            var products = await _context.Products
                .Where(p => serialNumbers.Contains(p.SerialNumber))
                .ToDictionaryAsync(p => p.SerialNumber);

            var outboundItems = new List<OutboundOrderItem>();

            foreach (var dto in dtoList)
            {
                if (!products.TryGetValue(dto.ProductSerialNumber, out var product))
                    continue;

                var outboundItem = new OutboundOrderItem
                {
                    Id = Guid.NewGuid(),
                    OutboundOrderId = outboundOrderId,
                    ProductInfoJson = JsonSerializer.Serialize(product),
                    ZoneId = dto.ZoneId,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                };

                outboundItems.Add(outboundItem);
            }

            if (outboundItems.Count == 0)
                return false;

            await _context.OutboundOrderItems.AddRangeAsync(outboundItems);
            await _context.SaveChangesAsync();

            return true;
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

            outboundOrderItem.Quantity = dto.Quantity;
            outboundOrderItem.UnitPrice = dto.UnitPrice;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
