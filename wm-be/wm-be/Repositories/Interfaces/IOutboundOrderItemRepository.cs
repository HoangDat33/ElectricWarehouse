using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Repositories.Interfaces
{
    public interface IOutboundOrderItemRepository
    {
        Task<List<OutboundOrderItem>> GetAllAsync();
        Task<OutboundOrderItem> GetByIdAsync(Guid id);
        Task<OutboundOrderItem> CreateAsync(CreateOutboundOrderItemDto dto);
        Task<bool> CreateFileAsync(List<CreateOutboundOrderItemFromFileDto> dto, Guid outboundOrderId);
        Task<bool> UpdateAsync(UpdateOutboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
