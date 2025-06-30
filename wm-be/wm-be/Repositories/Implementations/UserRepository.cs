using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using System.Linq.Dynamic.Core;
using wm_be.Helpers;
using wm_be.DTOs.Zone;
using wm_be.DTOs.UserZoneAssignment;

namespace wm_be.Repositories.Implementations
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        private readonly IZonesRepository _zoneRepository;
        public UserRepository(WarehouseManagementDbContext context, IMapper mapper, IZonesRepository zoneRepository) : base(context, mapper)
        {
            _zoneRepository = zoneRepository;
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

        public async Task<bool> ZoneAssignmentAsync(ZoneAssignmentDto dto)
        {
            var user = await GetByIdAsync(dto.UserId);
            var zone = await _zoneRepository.GetZoneByIdAsync(dto.ZoneId);

            if (user == null || zone == null )
            {
                return false;
            }

            var zoneAssignment = new UserZoneAssignment
            {
                ZoneId = dto.ZoneId,
                UserId = dto.UserId,
                StartDate = DateTimeOffset.FromUnixTimeSeconds(dto.StartDate).DateTime,
                EndDate = DateTimeOffset.FromUnixTimeSeconds(dto.EndDate).DateTime,
                Note = dto.Note,
                IsActive = dto.IsActive,
                AssignedById = dto.AssignedById,
            };
            await _context.UserZoneAssignments.AddAsync(zoneAssignment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ZoneUnassignmentAsync(ZoneUnassignmentDto dto)
        {
            var zoneAssignment = await _context.UserZoneAssignments
                .FirstOrDefaultAsync(uz => uz.UserId == dto.UserId && uz.ZoneId == dto.ZoneId && uz.IsActive);

            if (zoneAssignment == null)
            {
                return false;
            }

            zoneAssignment.IsActive = false;
            zoneAssignment.EndDate = DateTime.UtcNow;

            _context.UserZoneAssignments.Update(zoneAssignment);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
