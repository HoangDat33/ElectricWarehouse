using System;
using wm_be.DTOs.Warehouse;

namespace wm_be.Services.Interfaces;

public interface IWarehouseService
{
    public Task<List<ListWarehouseResponseDto>> GetListWarehouse(ListWarehouseRequestDto request);
    public Task<DetailWarehouseResponseDto> GetDetailWarehouse(DetailWarehouseRequestDto request);
    public Task CreateWarehouse(CreateWarehouseRequestDto request);
    public Task UpdateWarehouse(UpdateWarehouseRequestDto request);
    public Task DeleteWarehouse(DeleteWarehouseRequestDto request);
}
