using wm_be.Databases.Models;
using wm_be.DTOs.Roles;

namespace wm_be.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        Task<IQueryable<Role>> GetAllAsync();
        Task<Role> GetByIdAsync(Guid roldId);
        Task<Role> GetByNameAsync(string name);
        Task<Role> CreateAsync(CreateRoleDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> UpdateAsync(UpdateRoleDto dto);
    }
}
