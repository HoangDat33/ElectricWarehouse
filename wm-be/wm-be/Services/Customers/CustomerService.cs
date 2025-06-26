using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Customers;

namespace wm_be.Services.Customers
{
    public class CustomerService : ICustomerService
    {
        private WarehouseManagementDbContext _context;
        public CustomerService(WarehouseManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .Where(c => c.DeletedAt == null)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<bool> UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await GetByIdAsync(id);
            if (customer == null) return false;
            customer.DeletedAt = DateTime.Now;
            _context.Customers.Update(customer);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
