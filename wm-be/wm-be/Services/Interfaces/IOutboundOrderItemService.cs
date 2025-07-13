using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Services.Interfaces
{
    public interface IOutboundOrderItemService
    {
        Task<List<OutboundOrderItemDto>> GetAllAsync();
        Task<OutboundOrderItemDto> GetByIdAsync(Guid id);
        Task<OutboundOrderItem> CreateAsync(CreateOutboundOrderItemDto dto);
        Task<bool> CreateFileAsync(CreateOutboundOrderWithFileDto dto, Guid outboundOrderId);
        Task<bool> UpdateAsync(UpdateOutboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
