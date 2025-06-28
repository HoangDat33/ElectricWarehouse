using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Services.Interfaces
{
    public interface IOutboundOrderItemService
    {
        Task<OutboundOrderItem> CreateAsync(CreateOutboundOrderItemDto dto);
        Task<bool> UpdateAsync(UpdateOutboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
