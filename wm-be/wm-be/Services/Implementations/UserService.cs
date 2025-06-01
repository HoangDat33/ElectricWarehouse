using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<UserDto> GetDetail(Guid id)
        {
            var user = await _repo.GetDetail(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<List<UserDto>> GetLists()
        {
            return _mapper.Map<List<UserDto>>(await _repo.GetLists());
        }
    }
}
