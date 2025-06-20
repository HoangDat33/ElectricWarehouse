using System.Net;
using AutoMapper;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Zone;
using wm_be.Exceptions;
using wm_be.Helpers;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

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

    public async Task<IEnumerable<ZoneDto>> GetAllZonesAsync()
    {
        var zones = await _zonesRepository.GetAllZonesAsync();
        return _mapper.Map<IEnumerable<ZoneDto>>(zones);
    }

    public async Task<ZoneDto> GetZoneByIdAsync(Guid id)
    {
        var zone = await _zonesRepository.GetZoneByIdAsync(id);
        if (zone == null)
            throw new ApiException((int)HttpStatusCode.NotFound, $"Zone with ID {id} not found.");

        return _mapper.Map<ZoneDto>(zone);
    }

    public async Task<ZoneDto> UpdateZoneAsync(Guid id, UpdateZoneRequestDto updateDto)
    {
        var existingZone = await _zonesRepository.GetZoneByIdAsync(id);
        if (existingZone == null)
            throw new ApiException((int)HttpStatusCode.NotFound, $"Zone with ID {id} not found.");

        _mapper.Map(updateDto, existingZone);
        await _zonesRepository.UpdateZoneAsync(existingZone);
        return _mapper.Map<ZoneDto>(existingZone);
    }
}
