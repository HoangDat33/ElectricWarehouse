using System;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;

namespace wm_be.Services.InternalTransferItems
{
    public class InternalTransferItemService : IInternalTransferItemService
    {
        private readonly IInternalTransferItemRepository _repo;

        public InternalTransferItemService(IInternalTransferItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<InternalTransferItem>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<IEnumerable<InternalTransferItem>> GetByTransferIdAsync(Guid transferId)
        {
            return await _repo.GetByTransferIdAsync(transferId);
        }

        public async Task<InternalTransferItem?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<InternalTransferItem> CreateAsync(InternalTransferItem item)
        {
            return await _repo.CreateAsync(item);
        }

        public async Task<InternalTransferItem?> UpdateAsync(Guid id, InternalTransferItem updated)
        {
            return await _repo.UpdateAsync(id, updated);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }

}
