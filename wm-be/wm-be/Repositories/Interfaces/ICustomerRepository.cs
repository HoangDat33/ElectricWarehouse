using wm_be.Databases.Models;
using wm_be.DTOs.Customers;

namespace wm_be.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IQueryable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(Guid id);
        Task<Customer> CreateAsync(CreateCustomerDto customer);
        Task<bool> UpdateAsync(UpdateCustomerDto customer);
        Task<bool> DeleteAsync(Guid id);
    }
}
