using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class OutboundOrderService : IOutboundOrderService
    {

        private readonly IOutboundOrderRepository _repo;

        public OutboundOrderService(IOutboundOrderRepository repo)
        {
            _repo = repo;
        }
        public async Task<OutboundOrder> CreateAsync(CreateOutboundOrderDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<IQueryable<OutboundOrder>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<OutboundOrder> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<IQueryable<OutboundOrder>> GetForCustomerAsync(Guid customerId)
        {
            return await _repo.GetForCustomerAsync(customerId);
        }

        public async Task<bool> UpdateAsync(UpdateOutboundOrderDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
    }
}
