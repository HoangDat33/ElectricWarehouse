using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class OutboundOrderRepository : BaseRepository, IOutboundOrderRepository
    {
        public OutboundOrderRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<OutboundOrder> CreateAsync(CreateOutboundOrderDto dto)
        {
            var outboundOrder = new OutboundOrder
            {
                CustomerId = dto.CustomerId,
                Code = dto.Code,
                Status = dto.Status,
                TotalAmount = dto.TotalAmount,
                ShippingAddress = dto.ShippingAddress,
                ShippedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ShippedDate).DateTime,
                Note = dto.Note,
                CreatedById = dto.CreatedById,
                ApprovedById = dto.ApprovedById
            };

            await _context.OutboundOrders.AddAsync(outboundOrder);
            await _context.SaveChangesAsync();

            return outboundOrder;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var outboundOrder = await _context.OutboundOrders.FindAsync(id);

            if (outboundOrder == null)
            {
                return false;
            }
            _context.OutboundOrders.Remove(outboundOrder);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IQueryable<OutboundOrder>> GetAllAsync()
        {
            return await Task.FromResult(_context.OutboundOrders.Include(o => o.Customer));
        }

        public async Task<OutboundOrder> GetByIdAsync(Guid id)
        {
            return await _context.OutboundOrders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<bool> UpdateAsync(UpdateOutboundOrderDto dto)
        {
            var inboundOrder = await _context.OutboundOrders.FindAsync(dto.Id);

            if (inboundOrder == null)
            {
                return false;
            }

            inboundOrder.Code = dto.Code;
            inboundOrder.CustomerId = dto.CustomerId;
            inboundOrder.Status = dto.Status;
            inboundOrder.TotalAmount = dto.TotalAmount;
            inboundOrder.ShippingAddress = dto.ShippingAddress;
            inboundOrder.ShippedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ShippedDate).DateTime;
            inboundOrder.Note = dto.Note;
            inboundOrder.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
