using System.Net;
using AutoMapper;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Zone;
using wm_be.Exceptions;
using wm_be.Helpers;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Services.Implementations;

public class ZonesService : IZonesService
{
    private readonly IZonesRepository _zonesRepository;
    private readonly IMapper _mapper;

    public ZonesService(IZonesRepository zonesRepository, IMapper mapper)
    {
        _zonesRepository = zonesRepository;
        _mapper = mapper;
    }

    public async Task<ZoneDto> CreateZoneAsync(CreateZoneRequestDto createDto)
    {
        var zone = _mapper.Map<Zone>(createDto);
        var createdZone = await _zonesRepository.CreateZoneAsync(zone);
        return _mapper.Map<ZoneDto>(createdZone);
    }

    public async Task DeleteZoneAsync(Guid id)
    {
        var zone = await _zonesRepository.GetZoneByIdAsync(id);
        if (zone == null)
            throw new ApiException(404, $"Zone with ID {id} not found.");

        await _zonesRepository.DeleteZoneAsync(zone);
    }

    public async Task<IQueryable<ZoneDto>> GetAllZonesAsync()
    {
        var zones = await _zonesRepository.GetAllZonesAsync();
        return _mapper.ProjectTo<ZoneDto>(zones);
    }

    public async Task<ZoneDto> GetZoneByIdAsync(Guid id)
    {
        var zone = await _zonesRepository.GetZoneByIdAsync(id);
        if (zone == null)
            throw new ApiException((int)HttpStatusCode.NotFound, $"Zone with ID {id} not found.");

        return _mapper.Map<ZoneDto>(zone);
    }

    public async Task<IQueryable<ZoneDto>> GetAvailableZonesAsync()
    {
        var zones = await _zonesRepository.GetAllZonesAsync();
        var availableZones = zones.Where(z => z.Status == RecordStatus.Active && z.OccupiedCapacity < z.Capacity);
        return _mapper.ProjectTo<ZoneDto>(availableZones);
    }

    public async Task<ZoneDto> UpdateOccupiedCapacityAsync(Guid id, UpdateOccupiedCapacityDto updateDto)
    {
        var existingZone = await _zonesRepository.GetZoneByIdAsync(id);
        if (existingZone == null)
            throw new ApiException((int)HttpStatusCode.NotFound, $"Zone with ID {id} not found.");

        if (updateDto.OccupiedCapacity > existingZone.Capacity)
            throw new ApiException((int)HttpStatusCode.BadRequest, "OccupiedCapacity cannot exceed the zone's total capacity.");

        existingZone.OccupiedCapacity = updateDto.OccupiedCapacity;
        existingZone.UpdatedAt = DateTime.Now;
        
        await _zonesRepository.UpdateZoneAsync(existingZone);
        return _mapper.Map<ZoneDto>(existingZone);
    }

    public async Task<ZoneDto> UpdateZoneAsync(Guid id, CreateZoneRequestDto updateDto)
    {
        var existingZone = await _zonesRepository.GetZoneByIdAsync(id);
        if (existingZone == null)
            throw new ApiException((int)HttpStatusCode.NotFound, $"Zone with ID {id} not found.");

        // If trying to deactivate a zone that has occupied capacity, prevent the change
        if (updateDto.Status == RecordStatus.Inactive && existingZone.OccupiedCapacity > 0)
            throw new ApiException((int)HttpStatusCode.BadRequest, "Cannot deactivate a zone that has occupied capacity.");

        _mapper.Map(updateDto, existingZone);
        existingZone.UpdatedAt = DateTime.Now;
        await _zonesRepository.UpdateZoneAsync(existingZone);
        return _mapper.Map<ZoneDto>(existingZone);
    }

    public async Task<ZoneDto> UpdateZoneStatusAsync(Guid id, RecordStatus status)
    {
        var existingZone = await _zonesRepository.GetZoneByIdAsync(id);
        if (existingZone == null)
            throw new ApiException((int)HttpStatusCode.NotFound, $"Zone with ID {id} not found.");

        // If the zone is being deactivated and has occupied capacity, prevent the change
        if (status == RecordStatus.Inactive && existingZone.OccupiedCapacity > 0)
            throw new ApiException((int)HttpStatusCode.BadRequest, "Cannot deactivate a zone that has occupied capacity.");

        existingZone.Status = status;
        existingZone.UpdatedAt = DateTime.Now;
        
        var updatedZone = await _zonesRepository.UpdateZoneAsync(existingZone);
        return _mapper.Map<ZoneDto>(updatedZone);
    }
}
