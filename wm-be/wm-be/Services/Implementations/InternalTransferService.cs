using System;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;

namespace wm_be.Services.InternalTransfers
{
    public class InternalTransferService : IInternalTransferService
    {
        private readonly IInternalTransferRepository _repo;

        public InternalTransferService(IInternalTransferRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<InternalTransfer>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<InternalTransfer?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<InternalTransfer> CreateAsync(InternalTransfer transfer)
        {
            return await _repo.CreateAsync(transfer);
        }

        public async Task<InternalTransfer?> UpdateAsync(Guid id, InternalTransfer updated)
        {
            return await _repo.UpdateAsync(id, updated);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
