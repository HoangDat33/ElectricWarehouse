using wm_be.Databases.Models;
using wm_be.DTOs.Roles;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class RoleService : IRoleService
    {

        private readonly IRoleRepository _repo;

        public RoleService(IRoleRepository repo)
        {
            _repo = repo;
        }

        public async Task<Role> CreateAsync(CreateRoleDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<GetListRoleRespDto> GetAllAsync(GetListRoleReqDto dto)
        {
            return await _repo.GetAllAsync(dto);
        }

        public async Task<Role> GetByIdAsync(Guid roldId)
        {
            return await _repo.GetByIdAsync(roldId);
        }

        public async Task<Role> GetByNameAsync(string name)
        {
            return await _repo.GetByNameAsync(name);
        }

        public async Task<bool> UpdateAsync(UpdateRoleDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
    }
}
