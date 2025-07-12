using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;

namespace wm_be.Services.Interfaces
{
    public interface IInboundOrderItemService
    {
        Task<List<InboundOrderItemDto>> GetAllAsync();
        Task<InboundOrderItemDto> GetByIdAsync(Guid id);
        Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto);
        Task<bool> CreateFileAsync(List<CreateInboundOrderItemFromFileDto> dto, Guid inboundOrderId);
        Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
