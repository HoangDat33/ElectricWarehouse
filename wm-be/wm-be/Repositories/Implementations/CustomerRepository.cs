using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Customers;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<Customer> CreateAsync(CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                ContactPerson = dto.ContactPerson,
                TaxCode = dto.TaxCode,
                PersonCode = dto.PersonCode,
                Type = dto.CustomerType,
                Status = dto.Status,
                Note = dto.Note,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeletedAt = null
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }


        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await GetByIdAsync(id);
            if (customer == null) return false;
            customer.DeletedAt = DateTime.Now;
            _context.Customers.Update(customer);
            return await _context.SaveChangesAsync() > 0;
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

        public async Task<bool> UpdateAsync(UpdateCustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(dto.Id);
            if (customer == null)
                return false;

            customer.Name = dto.Name;
            customer.Phone = dto.Phone;
            customer.Email = dto.Email;
            customer.Address = dto.Address;
            customer.ContactPerson = dto.ContactPerson;
            customer.TaxCode = dto.TaxCode;
            customer.PersonCode = dto.PersonCode;
            customer.Type = dto.CustomerType;
            customer.Status = dto.Status;
            customer.Note = dto.Note;
            customer.UpdatedAt = DateTime.Now;

            _context.Customers.Update(customer);
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
