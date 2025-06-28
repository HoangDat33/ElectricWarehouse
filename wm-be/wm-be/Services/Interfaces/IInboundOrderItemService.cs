using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;

namespace wm_be.Services.Interfaces
{
    public interface IInboundOrderItemService
    {
        Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto);
        Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
