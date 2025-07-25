using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Customers;
using wm_be.Repositories.Interfaces;

namespace wm_be.Services.Customers
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;
        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<Customer>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Customer> CreateAsync(CreateCustomerDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(UpdateCustomerDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
