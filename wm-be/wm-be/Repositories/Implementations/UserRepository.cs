using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.Repositories.Interfaces;
using System.Linq.Dynamic.Core;
using wm_be.Helpers;
using wm_be.DTOs.Zone;
using wm_be.DTOs.UserZoneAssignment;
using System.Diagnostics.Metrics;
using static wm_be.Databases.Models.Enums;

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

        public async Task<bool> CreateAsync(CreateUserForAdminDto dto)
        {
            var newUser = new User
            {
                Username = dto.Username,
                Password = PasswordHelper.Hash("123456"),
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                RoleID = dto.Role,
                Status = dto.IsActive == "0" ? UserStatus.Active : UserStatus.Inactive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            // ✅ Thêm user vào DbSet trước để EF cấp Id cho newUser
            await _context.Users.AddAsync(newUser);

            // ✅ Thêm UserZoneAssignments nếu có
            if (dto.ZoneId != null && dto.ZoneId.Any())
            {
                foreach (var zoneId in dto.ZoneId)
                {
                    _context.UserZoneAssignments.Add(new UserZoneAssignment
                    {
                        UserId = newUser.Id,
                        ZoneId = zoneId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // ✅ Lưu vào DB
            var saved = await _context.SaveChangesAsync();
            return saved > 0;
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
                var assignments = activeAssignments
                    .Where(a => a.UserId == user.Id)
                    .ToList();

                return new UserResp
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    RoleName = user.Role.Name,
                    Status = user.Status,
                    Zone = assignments.Select(a => new ZoneDto
                    {
                        Id = a.Zone.Id,
                        Name = a.Zone.Name,
                        Description = a.Zone.Description,
                        Capacity = a.Zone.Capacity,
                        Status = a.Zone.Status,
                    }).ToList(),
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
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return null;

            var assignments = await _context.UserZoneAssignments
                .Where(a => a.UserId == id && a.IsActive)
                .Include(a => a.Zone)
                .ToListAsync();

            var userResp = new UserResp
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                RoleName = user.Role.Name,
                Status = user.Status,
                Zone = assignments.Select(a => new ZoneDto
                {
                    Id = a.Zone.Id,
                    Name = a.Zone.Name,
                    Description = a.Zone.Description,
                    Capacity = a.Zone.Capacity,
                    Status = a.Zone.Status,
                }).ToList(),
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

            // Cập nhật FullName nếu khác
            if (!string.IsNullOrWhiteSpace(dto.FullName) && user.FullName != dto.FullName)
            {
                user.FullName = dto.FullName;
            }

            // Cập nhật Email nếu khác
            if (!string.IsNullOrWhiteSpace(dto.Email) && user.Email != dto.Email)
            {
                user.Email = dto.Email;
            }

            // Cập nhật Phone nếu khác
            if (!string.IsNullOrWhiteSpace(dto.Phone) && user.Phone != dto.Phone)
            {
                user.Phone = dto.Phone;
            }

            // Cập nhật RoleID nếu khác
            if (dto.Role != Guid.Empty && user.RoleID != dto.Role)
            {
                user.RoleID = dto.Role;
                _context.Entry(user).Property(u => u.RoleID).IsModified = true; // ép EF tracking
            }

            // ✅ Cập nhật Status nếu khác
            var newStatus = dto.IsActive == "0" ? UserStatus.Active : UserStatus.Inactive;
            if (user.Status != newStatus)
            {
                user.Status = newStatus;
                _context.Entry(user).Property(u => u.Status).IsModified = true; // ép EF tracking
            }

            // ✅ Cập nhật UserZoneAssignments
            if (dto.ZoneId != null && dto.ZoneId.Any())
            {
                var existingAssignments = _context.UserZoneAssignments.Where(x => x.UserId == dto.Id);
                _context.UserZoneAssignments.RemoveRange(existingAssignments);

                foreach (var zoneId in dto.ZoneId)
                {
                    _context.UserZoneAssignments.Add(new UserZoneAssignment
                    {
                        UserId = dto.Id,
                        ZoneId = zoneId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // ✅ Cập nhật UpdatedAt
            user.UpdatedAt = DateTime.UtcNow;
            _context.Entry(user).Property(u => u.UpdatedAt).IsModified = true;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateProfile(UpdateProfileDto dto, Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return false;

            if (!IsEmpty.Check(dto.FullName))
            {
                user.FullName = dto.FullName;
            }
            if (!IsEmpty.Check(dto.Email))
            {
                user.Email = dto.Email;
            }
            if (!IsEmpty.Check(dto.Phone))
            {
                user.Phone = dto.Phone;
            }

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ZoneAssignmentAsync(ZoneAssignmentDto dto)
        {
            var user = await GetByIdAsync(dto.UserId);
            var zone = await _zoneRepository.GetZoneByIdAsync(dto.ZoneId);

            if (user == null || zone == null)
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
