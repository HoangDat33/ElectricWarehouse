using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Suppliers;
using wm_be.Repositories.Interfaces;

namespace wm_be.Services.Suppliers
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repo;
        public SupplierService(ISupplierRepository repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<Supplier>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Supplier?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Supplier> CreateAsync(CreateSupplierDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(UpdateSupplierDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
