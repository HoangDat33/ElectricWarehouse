using wm_be.Databases.Models;
using wm_be.DTOs.Users;

namespace wm_be.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetLists();

        Task<UserDto> GetDetail(Guid id);
    }
}
