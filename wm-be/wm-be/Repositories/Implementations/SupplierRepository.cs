using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Suppliers;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Suppliers;

namespace wm_be.Repositories.Implementations
{
    public class SupplierRepository : BaseRepository, ISupplierRepository
    {
        public SupplierRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<Supplier> CreateAsync(CreateSupplierDto dto)
        {
            var supplier = new Supplier
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                ContactPerson = dto.ContactPerson,
                TaxCode = dto.TaxCode,
                PersonCode = dto.PersonCode,
                Type = dto.SupplierType,
                Status = dto.Status,
                Note = dto.Note,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }


        public async Task<bool> DeleteAsync(Guid id)
        {
            var supplier = await GetByIdAsync(id);
            if (supplier == null) return false;
            supplier.DeletedAt = DateTime.Now;
            _context.Suppliers.Update(supplier);
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<IQueryable<Supplier>> GetAllAsync()
        {
            var query = _context.Suppliers
                .Where(s => s.DeletedAt == null);

            return Task.FromResult(query);
        }

        public async Task<Supplier?> GetByIdAsync(Guid id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);
        }

        public async Task<bool> UpdateAsync(UpdateSupplierDto dto)
        {
            var supplier = await _context.Suppliers.FindAsync(dto.Id);
            if (supplier == null) return false;

            supplier.Name = dto.Name;
            supplier.Phone = dto.Phone;
            supplier.Email = dto.Email;
            supplier.Address = dto.Address;
            supplier.ContactPerson = dto.ContactPerson;
            supplier.TaxCode = dto.TaxCode;
            supplier.PersonCode = dto.PersonCode;
            supplier.Type = dto.SupplierType;
            supplier.Status = dto.Status;
            supplier.Note = dto.Note;
            supplier.UpdatedAt = DateTime.Now;

            _context.Suppliers.Update(supplier);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
