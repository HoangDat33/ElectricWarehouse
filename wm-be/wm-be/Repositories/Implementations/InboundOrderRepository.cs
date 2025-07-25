using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.Repositories.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Repositories.Implementations
{
    public class InboundOrderRepository : BaseRepository, IInboundOrderRepository
    {
        public InboundOrderRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }
        public async Task<InboundOrder> CreateAsync(CreateInboundOrderDto dto)
        {
            var inboundOrder = new InboundOrder
            {
                SupplierId = dto.SupplierId,
                Code = dto.Code,
                Status = dto.Status,
                TotalAmount = dto.TotalAmount,
                ExpectedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ExpectedDate).DateTime,
                ReceivedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ReceivedDate).DateTime,
                Note = dto.Note,
                CreatedById = dto.CreatedById,
                ApprovedById = dto.ApprovedById
            };

            await _context.InboundOrders.AddAsync(inboundOrder);
            await _context.SaveChangesAsync();

            return inboundOrder;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var inboundOrder = await _context.InboundOrders.FindAsync(id);

            if (inboundOrder == null)
            {
                return false;
            }

            // Xóa InboundOrder và các liên kết liên quan
            _context.InboundOrders.Remove(inboundOrder);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<IQueryable<InboundOrder>> GetAllAsync()
        {
            return await Task.FromResult(_context.InboundOrders.Include(i => i.Supplier));
        }

        public Task<IQueryable<InboundOrder>> GetAllForSupplierAsync(Guid supplierId)
        {
            var query = _context.InboundOrders
                .Include(i => i.Supplier)
                .Where(i => i.SupplierId == supplierId);

            return Task.FromResult(query);
        }


        public async Task<InboundOrder> GetByIdAsync(Guid id)
        {
            var inbound = await _context.InboundOrders
                .Include(i => i.Supplier)
                .FirstOrDefaultAsync(i => i.Id == id);

            return inbound;
        }
        public async Task<bool> UpdateAsync(UpdateInboundOrderDto dto)
        {
            var inboundOrder = await _context.InboundOrders.FindAsync(dto.Id);

            if (inboundOrder == null)
            {
                return false;
            }

            inboundOrder.Code = dto.Code;
            inboundOrder.SupplierId = dto.SupplierId;
            inboundOrder.Status = dto.Status;
            inboundOrder.TotalAmount = dto.TotalAmount;
            inboundOrder.ExpectedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ExpectedDate).DateTime;
            inboundOrder.ReceivedDate = DateTimeOffset.FromUnixTimeSeconds(dto.ReceivedDate).DateTime;
            inboundOrder.Note = dto.Note;
            inboundOrder.ApprovedById = dto.ApprovedById;
            inboundOrder.CreatedById = dto.CreatedById;
            inboundOrder.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
