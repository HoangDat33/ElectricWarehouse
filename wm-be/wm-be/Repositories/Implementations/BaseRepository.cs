using AutoMapper;
using wm_be.Databases.Models;

namespace wm_be.Repositories.Implementations
{
    public class BaseRepository
    {
        protected WarehouseManagementDbContext _context;
        protected readonly IMapper _mapper;
        public BaseRepository(WarehouseManagementDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
