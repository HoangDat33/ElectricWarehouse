using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class InboundOrderService : IInboundOrderService
    {
        private readonly IInboundOrderRepository _repo;

        public InboundOrderService(IInboundOrderRepository repo)
        {
            _repo = repo;
        }

        public async Task<InboundOrder> CreateAsync(CreateInboundOrderDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<IQueryable<InboundOrder>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<IQueryable<InboundOrder>> GetAllForSupplierAsync(Guid supplierId)
        {
            return await _repo.GetAllForSupplierAsync(supplierId);
        }

        public async Task<InboundOrder> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(UpdateInboundOrderDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
    }
}
