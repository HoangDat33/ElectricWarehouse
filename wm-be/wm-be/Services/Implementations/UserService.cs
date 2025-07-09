using AutoMapper;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.DTOs.UserZoneAssignment;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<bool> CheckEmailOrUsernameExitAsync(string email, string username)
        {
            return await _repo.CheckEmailOrUsernameExitAsync(email, username);
        }

        public async Task<User> CheckUserExitAsync(string username, string password)
        {
            return await _repo.CheckUserExitAsync(username, password);
        }

        public async Task<bool> CreateAsync(CreateUserForAdminDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<List<UserResp>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<List<UserResp>> GetAllByRole(Guid roleId)
        {
            return await _repo.GetAllByRole(roleId);
        }

        public async Task<UserResp> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<User> RegisterAsync(CreateUserDto dto)
        {
            return await _repo.RegisterAsync(dto);
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> UpdateProfile(UpdateProfileDto dto, Guid userId)
        {
            return await _repo.UpdateProfile(dto, userId);
        }

        public async Task<bool> ZoneAssignmentAsync(ZoneAssignmentDto dto)
        {
            return await _repo.ZoneAssignmentAsync(dto);
        }

        public async Task<bool> ZoneUnassignmentAsync(ZoneUnassignmentDto dto)
        {
            return await _repo.ZoneUnassignmentAsync(dto);
        }
    }
}
