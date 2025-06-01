using wm_be.Databases.Models;
using wm_be.DTOs.Users;

namespace wm_be.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<GetListUserRespDto> GetLists(GetListUserReqDto dto);
        Task<UserResp> GetDetail(Guid id);
        Task<User> CheckUserExit(string username, string password);
        Task<bool> CheckEmailOrUsernameExit(string email, string username);
        Task<User> RegisterAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(UpdateUserDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
