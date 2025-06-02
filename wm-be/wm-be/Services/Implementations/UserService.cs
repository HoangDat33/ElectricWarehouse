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

        public async Task<bool> CheckEmailOrUsernameExit(string email, string username)
        {
            return await _repo.CheckEmailOrUsernameExit(email, username);
        }

        public async Task<User> CheckUserExit(string username, string password)
        {
            return await _repo.CheckUserExit(username, password);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<UserResp> GetDetail(Guid id)
        {
            var user = await _repo.GetDetail(id);
            return _mapper.Map<UserResp>(user);
        }

        public async Task<GetListUserRespDto> GetLists(GetListUserReqDto dto)
        {
            return await _repo.GetLists(dto);
        }

        public async Task<User> RegisterAsync(CreateUserDto dto)
        {
            return await _repo.RegisterAsync(dto);
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
    }
}
