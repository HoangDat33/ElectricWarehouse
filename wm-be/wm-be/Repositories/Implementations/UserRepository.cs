using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;

namespace wm_be.Repositories.Implementations
{
    public class UserRepository : BaseRepository ,IUserRepository
    {
        public UserRepository(WarehouseManagementDbContext context) : base(context)
        {
        } 
        
        // Đã tạo instance của DbContext
        // Dùng context. để gọi các entity trong DB nhé!!

        public Task<User> GetDetail(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<List<User>> GetLists()
        {
            throw new NotImplementedException();
        }
    }
}
