using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using System.Linq.Dynamic.Core;
using wm_be.Helpers;
using wm_be.DTOs.Zone;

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


        public async Task<List<UserResp>> GetAllAsync()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .ToListAsync();

            var activeAssignments = await _context.UserZoneAssignments
                .Where(a => a.IsActive)
                .Include(a => a.Zone)
                .ToListAsync();

            var result = users.Select(user =>
            {
                var assignment = activeAssignments.FirstOrDefault(a => a.UserId == user.Id);

                return new UserResp
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    RoleName = user.Role.Name,
                    Status = user.Status,
                    Zone = assignment != null ? new ZoneDto
                    {
                        Id = assignment.Zone.Id,
                        Name = assignment.Zone.Name,
                        Description = assignment.Zone.Description,
                        Capacity = assignment.Zone.Capacity,
                        Status = assignment.Zone.Status,
                    } : null,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    DeletedAt = user.DeletedAt
                };
            }).ToList();

            return result;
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
            // 1️⃣ Lấy User kèm Role
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return null;

            // 2️⃣ Lấy phân công Zone còn hiệu lực (IsActive=true)
            var assignment = await _context.UserZoneAssignments
                .Where(a => a.UserId == id && a.IsActive)
                .Include(a => a.Zone)
                .FirstOrDefaultAsync();

            // 3️⃣ Tạo UserResp thủ công (thay vì AutoMapper, để lấy Zone)
            var userResp = new UserResp
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                RoleName = user.Role.Name,
                Status = user.Status,
                Zone = assignment != null ? new ZoneDto
                {
                    Id = assignment.Zone.Id,
                    Name = assignment.Zone.Name,
                    Description = assignment.Zone.Description,
                    Capacity = assignment.Zone.Capacity,
                    Status = assignment.Zone.Status,
                } : null,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                DeletedAt = user.DeletedAt
            };

            return userResp;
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
