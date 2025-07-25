using wm_be.Databases.Models;
using wm_be.DTOs.Suppliers;

namespace wm_be.Repositories.Interfaces
{
    public interface ISupplierRepository
    {
        Task<IQueryable<Supplier>> GetAllAsync();
        Task<Supplier?> GetByIdAsync(Guid id);
        Task<Supplier> CreateAsync(CreateSupplierDto dto);
        Task<bool> UpdateAsync(UpdateSupplierDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
