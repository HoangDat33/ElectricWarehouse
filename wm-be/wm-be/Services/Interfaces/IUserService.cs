using wm_be.Databases.Models;
using wm_be.DTOs.Users;

namespace wm_be.Services.Interfaces
{
    public interface IUserService
    {
        Task<GetListUserRespDto> GetAllAsync(GetListUserReqDto dto);
        Task<UserResp> GetByIdAsync(Guid id);
        Task<User> RegisterAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(UpdateUserDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<User> CheckUserExitAsync(string username, string password);
        Task<bool> CheckEmailOrUsernameExitAsync(string email, string username); 
        Task<List<UserResp>> GetAllByRole(Guid roleId);
    }
}
