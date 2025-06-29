using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.OutboundOrder;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class OutboundOrderItemService : IOutboundOrderItemService
    {
        private readonly IOutboundOrderItemRepository _repo;

        public OutboundOrderItemService(IOutboundOrderItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<OutboundOrderItem> CreateAsync(CreateOutboundOrderItemDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<bool> UpdateAsync(UpdateOutboundOrderItemDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
    }
}
