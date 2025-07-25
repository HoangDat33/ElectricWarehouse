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

        public Task<IQueryable<OutboundOrder>> GetForCustomerAsync(Guid customerId)
        {
            var query = _context.OutboundOrders
                .Include(i => i.Customer)
                .Where(i => i.CustomerId == customerId);
            return Task.FromResult(query);
        }

        public async Task<bool> UpdateAsync(UpdateOutboundOrderDto dto)
        {
            var ouboundOrder = await _context.OutboundOrders.FindAsync(dto.Id);

            if (ouboundOrder == null)
            {
                return false;
            }

            ouboundOrder.Code = dto.Code;
            ouboundOrder.CustomerId = dto.CustomerId;
            ouboundOrder.Status = dto.Status;
            ouboundOrder.TotalAmount = dto.TotalAmount;
            ouboundOrder.ShippingAddress = dto.ShippingAddress;
            ouboundOrder.ShippedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ShippedDate).DateTime;
            ouboundOrder.Note = dto.Note;
            ouboundOrder.UpdatedAt = DateTime.Now;
            ouboundOrder.ApprovedById = dto.ApprovedById;
            ouboundOrder.CreatedById = dto.CreatedById;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
