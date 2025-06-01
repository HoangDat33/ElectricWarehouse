using System.Linq.Dynamic.Core;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace wm_be.Repositories.Implementations
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        private readonly WarehouseManagementDbContext _context;
        private readonly IMapper _mapper;

        public UserRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<bool> CheckEmailOrUsernameExit(string email, string username)
        {
            return await _context.Users.AnyAsync(u => u.Email == email || u.Username == username);
        }

        public async Task<User> CheckUserExit(string username, string password)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<UserResp> GetDetail(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            return user == null ? null : _mapper.Map<UserResp>(user);
        }

        public async Task<GetListUserRespDto> GetLists(GetListUserReqDto dto)
        {
            var query = _context.Users.AsQueryable();

            // Filter - Search
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                query = query.Where(u =>
                    u.Username.Contains(dto.Search) ||
                    u.Email.Contains(dto.Search) ||
                    u.FirstName.Contains(dto.Search) ||
                    u.LastName.Contains(dto.Search));
            }

            // Filter - Role
            if (dto.Role.HasValue)
            {
                query = query.Where(u => (int)u.Role == dto.Role.Value);
            }

            // Filter - Status
            if (dto.Status.HasValue)
            {
                query = query.Where(u => (int)u.Status == dto.Status.Value);
            }

            // Tổng số bản ghi
            var total = await query.CountAsync();

            // Sort động
            var sortBy = !string.IsNullOrEmpty(dto.SortBy) ? dto.SortBy : "CreatedAt";
            var sortDir = dto.SortDirection?.ToUpper() == "ASC" ? "ASC" : "DESC";
            query = query.OrderBy($"{sortBy} {sortDir}");

            // Paging
            var users = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            // Mapping
            var mappedUsers = _mapper.Map<List<UserResp>>(users);

            return new GetListUserRespDto
            {
                Total = total,
                Items = mappedUsers
            };
        }


        public async Task<User> RegisterAsync(CreateUserDto dto)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                Username = dto.Username,
                Password = dto.Password,
                Status = dto.Status,
                Role = dto.Role,
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(dto.Id);
            if (user == null) return false;

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.Avatar = dto.Avatar;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
