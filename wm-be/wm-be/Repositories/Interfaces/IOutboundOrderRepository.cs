using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Repositories.Interfaces
{
    public interface IOutboundOrderRepository
    {
        Task<IQueryable<OutboundOrder>> GetAllAsync();
        Task<IQueryable<OutboundOrder>> GetForCustomerAsync(Guid customerId);
        Task<OutboundOrder> GetByIdAsync(Guid id);
        Task<OutboundOrder> CreateAsync(CreateOutboundOrderDto dto);
        Task<bool> UpdateAsync(UpdateOutboundOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
