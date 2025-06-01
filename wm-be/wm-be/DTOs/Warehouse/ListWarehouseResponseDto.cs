using System;
using wm_be.DTOs.Users;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Warehouse;

public class ListWarehouseResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public double TotalCapacity { get; set; }
    public double CurrentCapacity { get; set; }
    public Guid ManageById { get; set; }
    public UserDto Manager { get; set; }
    public List<UserDto> Staffs { get; set; }
    public List<ZoneDto> Zones { get; set; }
    public RecordStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public class ZoneDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public double TotalCapacity { get; set; }
        public double CurrentCapacity { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
