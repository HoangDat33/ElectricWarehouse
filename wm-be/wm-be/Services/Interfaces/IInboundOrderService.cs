using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.Zone;

namespace wm_be.Services.Interfaces
{
    public interface IInboundOrderService
    {
        Task<IQueryable<InboundOrder>> GetAllAsync();
        Task<IQueryable<InboundOrder>> GetAllForSupplierAsync(Guid supplierId);
        Task<InboundOrder> GetByIdAsync(Guid id);
        Task<InboundOrder> CreateAsync(CreateInboundOrderDto dto);
        Task<bool> UpdateAsync(UpdateInboundOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
