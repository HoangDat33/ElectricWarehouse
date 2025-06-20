using System;
using wm_be.DTOs.Zone;

namespace wm_be.Services.Interfaces;

public interface IZonesService
{
    Task<IEnumerable<ZoneDto>> GetAllZonesAsync();
    Task<ZoneDto> GetZoneByIdAsync(Guid id);
    Task<ZoneDto> CreateZoneAsync(CreateZoneRequestDto createDto);
    Task<ZoneDto> UpdateZoneAsync(Guid id, UpdateZoneRequestDto updateDto);
    Task DeleteZoneAsync(Guid id);
}
