using System;
using wm_be.DTOs.Zone;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Services.Interfaces;

public interface IZonesService
{
    Task<IQueryable<ZoneDto>> GetAllZonesAsync();
    Task<IQueryable<ZoneDto>> GetAvailableZonesAsync();
    Task<ZoneDto> GetZoneByIdAsync(Guid id);
    Task<ZoneDto> CreateZoneAsync(CreateZoneRequestDto createDto);
    Task<ZoneDto> UpdateZoneAsync(Guid id, CreateZoneRequestDto updateDto);
    Task<ZoneDto> UpdateOccupiedCapacityAsync(Guid id, UpdateOccupiedCapacityDto updateDto);
    Task<ZoneDto> UpdateZoneStatusAsync(Guid id, RecordStatus status);
    Task DeleteZoneAsync(Guid id);
}
