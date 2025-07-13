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
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.SerialNumber == dto.ProductSerialNumber);
            var inboundItem = new InboundOrderItem
            {
                InboundOrderId = dto.InboundOrderId,
                ProductInfoJson = JsonSerializer.Serialize(product),
                ZoneId = dto.ZoneId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
            };

            await _context.InboundOrderItems.AddAsync(inboundItem);
            await _context.SaveChangesAsync();

            return inboundItem;
        }

        public async Task<bool> CreateFileAsync(List<CreateInboundOrderItemFromFileDto> dtoList, Guid inboundOrderId)
        {
            if (dtoList == null || !dtoList.Any())
                return false;

            var serialNumbers = dtoList.Select(d => d.ProductSerialNumber).Distinct().ToList();
            var products = await _context.Products
                .Where(p => serialNumbers.Contains(p.SerialNumber))
                .ToDictionaryAsync(p => p.SerialNumber);

            var inboundItems = new List<InboundOrderItem>();

            foreach (var dto in dtoList)
            {
                if (!products.TryGetValue(dto.ProductSerialNumber, out var product))
                    continue;

                var inboundItem = new InboundOrderItem
                {
                    Id = Guid.NewGuid(),
                    InboundOrderId = inboundOrderId,
                    ProductInfoJson = JsonSerializer.Serialize(product),
                    ZoneId = dto.ZoneId,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                };

                inboundItems.Add(inboundItem);
            }

            if (inboundItems.Count == 0)
                return false;

            await _context.InboundOrderItems.AddRangeAsync(inboundItems);
            await _context.SaveChangesAsync();

            return true;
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

            inboundOrderItem.Quantity = dto.Quantity;
            inboundOrderItem.UnitPrice = dto.UnitPrice;
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
