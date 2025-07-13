using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Repositories.Interfaces
{
    public interface IInboundOrderItemRepository
    {
        IQueryable<InboundOrderItem> GetAllAsync();
        Task<InboundOrderItem> GetByIdAsync(Guid id);
        Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto);
        Task<bool> CreateFileAsync(List<CreateInboundOrderItemFromFileDto> dto, Guid inboundOrderId);
        Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
