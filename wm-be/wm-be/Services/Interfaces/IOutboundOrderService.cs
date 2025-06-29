using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Services.Interfaces
{
    public interface IOutboundOrderService
    {
        Task<OutboundOrder> CreateAsync(CreateOutboundOrderDto dto);
        Task<bool> UpdateAsync(UpdateOutboundOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
