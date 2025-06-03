using wm_be.Databases;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using wm_be.Repositories.Implementations;

namespace wm_be.Repositories.Implementations
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(WarehouseManagementDbContext context) : base(context)
        {
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await context.Customers
                .Where(c => c.DeletedAt == null)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            return customer;
        }

        public async Task<bool> UpdateAsync(Customer customer)
        {
            context.Customers.Update(customer);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await GetByIdAsync(id);
            if (customer == null) return false;
            customer.DeletedAt = DateTime.Now;
            context.Customers.Update(customer);
            return await context.SaveChangesAsync() > 0;
        }
    }
}
