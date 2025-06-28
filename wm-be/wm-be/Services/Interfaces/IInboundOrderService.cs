using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;

namespace wm_be.Services.Interfaces
{
    public interface IInboundOrderService
    {
        Task<InboundOrder> CreateAsync(CreateInboundOrderDto dto);
        Task<bool> UpdateAsync(UpdateInboundOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
