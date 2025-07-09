using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.DTOs.UserZoneAssignment;

namespace wm_be.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<UserResp>> GetAllAsync();
        Task<UserResp> GetByIdAsync(Guid id);
        Task<User> RegisterAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(UpdateUserDto dto);
        Task<bool> CreateAsync(CreateUserForAdminDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<User> CheckUserExitAsync(string username, string password);
        Task<bool> CheckEmailOrUsernameExitAsync(string email, string username);
        Task<List<UserResp>> GetAllByRole(Guid roleId);
        Task<bool> ZoneAssignmentAsync(ZoneAssignmentDto dto);
        Task<bool> ZoneUnassignmentAsync(ZoneUnassignmentDto dto);
        Task<bool> UpdateProfile(UpdateProfileDto dto, Guid userId);
    }
}
