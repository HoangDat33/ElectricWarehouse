using AutoMapper;
using wm_be.DTOs.Customers;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;

namespace wm_be.Services.Implementations
{
    public class CustomerService
    {
        private readonly ICustomerRepository _repo;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<CustomerDto?> GetByIdAsync(Guid id)
        {
            var customer = await _repo.GetByIdAsync(id);
            if (customer == null) return null;
            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _repo.GetAllAsync();
            return _mapper.Map<List<CustomerDto>>(customers);
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto createDto)
        {
            var customer = _mapper.Map<Customer>(createDto);
            var created = await _repo.CreateAsync(customer);
            return _mapper.Map<CustomerDto>(created);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateCustomerDto updateDto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            _mapper.Map(updateDto, existing);
            existing.UpdatedAt = DateTime.Now;

            return await _repo.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
