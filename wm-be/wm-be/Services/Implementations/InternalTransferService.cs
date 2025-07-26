using System;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.InternalTransfer;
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

        public async Task<IQueryable<InternalTransfer>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<InternalTransfer?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<InternalTransfer> CreateAsync(CreateInternalTransferDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<InternalTransfer?> UpdateAsync(UpdateInternalTransferDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
