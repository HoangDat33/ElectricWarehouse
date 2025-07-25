using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;

namespace wm_be.Repositories.Interfaces
{
    public interface IInboundOrderRepository
    {
        Task<IQueryable<InboundOrder>> GetAllAsync();
        Task<IQueryable<InboundOrder>> GetAllForSupplierAsync(Guid supplierId);
        Task<InboundOrder> CreateAsync(CreateInboundOrderDto dto);
        Task<InboundOrder> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(UpdateInboundOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
