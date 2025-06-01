using wm_be.Databases.Models;

namespace wm_be.Repositories.Implementations
{
    public class BaseRepository
    {
        protected WarehouseManagementDbContext context;
        public BaseRepository(WarehouseManagementDbContext _context)
        {
            context = _context;
        }
    }
}
