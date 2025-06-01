using AutoMapper;
using wm_be.DTOs.Suppliers;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;

namespace wm_be.Services.Implementations
{
    public class SupplierService
    {
        private readonly ISupplierRepository _repo;
        private readonly IMapper _mapper;

        public SupplierService(ISupplierRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<SupplierDto?> GetByIdAsync(Guid id)
        {
            var supplier = await _repo.GetByIdAsync(id);
            if (supplier == null) return null;
            return _mapper.Map<SupplierDto>(supplier);
        }

        public async Task<List<SupplierDto>> GetAllAsync()
        {
            var suppliers = await _repo.GetAllAsync();
            return _mapper.Map<List<SupplierDto>>(suppliers);
        }

        public async Task<SupplierDto> CreateAsync(CreateSupplierDto createDto)
        {
            var supplier = _mapper.Map<Supplier>(createDto);
            var created = await _repo.CreateAsync(supplier);
            return _mapper.Map<SupplierDto>(created);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateSupplierDto updateDto)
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
