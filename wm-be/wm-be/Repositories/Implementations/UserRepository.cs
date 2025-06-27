using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using System.Linq.Dynamic.Core;
using wm_be.Helpers;

namespace wm_be.Repositories.Implementations
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        public UserRepository(WarehouseManagementDbContext context, IMapper mapper) : base(context, mapper)
        {
        }

        public async Task<bool> CheckEmailOrUsernameExitAsync(string email, string username)
        {
            return await _context.Users.AnyAsync(u => u.Email == email || u.Username == username);
        }

        public async Task<User> CheckUserExitAsync(string username, string password)
        {
            return await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<GetListUserRespDto> GetAllAsync(GetListUserReqDto dto)
        {
            var query = _context.Users.AsQueryable();

            // Filter - Search
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                query = query.Where(u =>
                    u.Username.Contains(dto.Search) ||
                    u.Email.Contains(dto.Search) ||
                    u.FullName.Contains(dto.Search));
            }

            // Filter - Role
            if (dto.Role.HasValue)
            {
                query = query.Where(u => u.RoleID == dto.Role.Value);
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

        public async Task<List<UserResp>> GetAllByRole(Guid roleId)
        {
            var users = await _context.Users
                .Where(u => u.RoleID == roleId)
                .ToListAsync();

            return _mapper.Map<List<UserResp>>(users);
        }


        public async Task<UserResp> GetByIdAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            return user == null ? null : _mapper.Map<UserResp>(user);
        }

        public async Task<User> RegisterAsync(CreateUserDto dto)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                Username = dto.Username,
                Password = PasswordHelper.Hash(dto.Password),
                RoleID = dto.Role.Id,
                Status = dto.Status,
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(dto.Id);
            if (user == null) return false;

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            user.Phone = dto.Phone;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
