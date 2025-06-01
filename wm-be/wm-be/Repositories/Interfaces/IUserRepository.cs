using wm_be.Databases.Models;

namespace wm_be.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetLists();

        Task<User> GetDetail(Guid id);
    }
}
