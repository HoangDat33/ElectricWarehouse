using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class InboundOrderItemService : IInboundOrderItemService
    {
        private readonly IInboundOrderItemRepository _repo;

        public InboundOrderItemService(IInboundOrderItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
    }
}
