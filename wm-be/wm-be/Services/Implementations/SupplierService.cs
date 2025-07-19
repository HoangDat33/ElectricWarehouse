using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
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

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Supplier?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Supplier> CreateAsync(Supplier supplier)
        {
            return await _repo.CreateAsync(supplier);
        }

        public async Task<bool> UpdateAsync(Supplier supplier)
        {
            return await _repo.UpdateAsync(supplier);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
