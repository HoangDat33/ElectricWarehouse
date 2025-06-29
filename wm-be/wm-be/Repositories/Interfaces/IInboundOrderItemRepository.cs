using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;

namespace wm_be.Repositories.Interfaces
{
    public interface IInboundOrderItemRepository
    {
        IQueryable<InboundOrderItem> GetAllAsync();
        Task<InboundOrderItem> GetByIdAsync(Guid id);
        Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto);
        Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
