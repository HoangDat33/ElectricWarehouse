using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Roles;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using System.Linq.Dynamic.Core;

namespace wm_be.Repositories.Implementations
{
    public class RoleRepository : BaseRepository, IRoleRepository
    {
        public RoleRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<Role> CreateAsync(CreateRoleDto dto)
        {
            var role = new Role
            {
                Name = dto.Name,
                Description = dto.Description
            };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return false;

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<GetListRoleRespDto> GetAllAsync(GetListRoleReqDto dto)
        {
            var query = _context.Roles.AsQueryable();

            // Filter - Search
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                query = query.Where(u =>
                    u.Name.Contains(dto.Search));
            }

            // Tổng số bản ghi
            var total = await query.CountAsync();

            // Sort động
            var sortBy = !string.IsNullOrEmpty(dto.SortBy) ? dto.SortBy : "CreatedAt";
            var sortDir = dto.SortDirection?.ToUpper() == "ASC" ? "ASC" : "DESC";
            query = query.OrderBy($"{sortBy} {sortDir}");

            // Paging
            var roles = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            return new GetListRoleRespDto
            {
                Total = total,
                Items = roles
            }; throw new NotImplementedException();
        }

        public async Task<Role> GetByIdAsync(Guid roldId)
        {
            var role = await _context.Roles.FindAsync(roldId);
            return role == null ? null : role;
        }

        public async Task<Role> GetByNameAsync(string name)
        {
            return await _context.Roles.FirstAsync(r => r.Name == name);
        }

        public async Task<bool> UpdateAsync(UpdateRoleDto dto)
        {
            var role = await _context.Roles.FindAsync(dto.Id);
            if (role == null) return false;

            role.Name = dto.Name;
            role.Description = dto.Description;

            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
