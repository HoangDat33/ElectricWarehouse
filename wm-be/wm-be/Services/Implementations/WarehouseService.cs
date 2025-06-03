using System;
using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Warehouse;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Services.Implementations;

public class WarehouseService : IWarehouseService
{
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IMapper _mapper;

    public WarehouseService(IWarehouseRepository warehouseRepository, IMapper mapper)
    {
        _warehouseRepository = warehouseRepository;
        _mapper = mapper;
    }

    public async Task<List<ListWarehouseResponseDto>> GetListWarehouse(
        ListWarehouseRequestDto request
    )
    {
        var warehouses = await _warehouseRepository.GetList(request);
        return _mapper.Map<List<ListWarehouseResponseDto>>(warehouses);
    }

    public async Task<DetailWarehouseResponseDto> GetDetailWarehouse(
        DetailWarehouseRequestDto request
    )
    {
        var warehouse = await _warehouseRepository.GetById(request.Id);
        if (warehouse == null)
            throw new Exception("Warehouse not found");

        return _mapper.Map<DetailWarehouseResponseDto>(warehouse);
    }

    public async Task CreateWarehouse(CreateWarehouseRequestDto request)
    {
        var warehouse = _mapper.Map<Warehouse>(request);
        await _warehouseRepository.Create(warehouse);
    }

    public async Task UpdateWarehouse(UpdateWarehouseRequestDto request)
    {
        var warehouse = _mapper.Map<Warehouse>(request);
        await _warehouseRepository.Update(warehouse);
    }

    public async Task DeleteWarehouse(DeleteWarehouseRequestDto request)
    {
        await _warehouseRepository.Delete(request.Id);
    }
}
