using System;
using wm_be.Databases.Models;
using wm_be.DTOs.Warehouse;

namespace wm_be.Repositories.Interfaces;

public interface IWarehouseRepository
{
    Task<Warehouse> GetById(Guid id);
    Task<List<Warehouse>> GetList(ListWarehouseRequestDto request);
    Task<Warehouse> Create(Warehouse warehouse);
    Task<Warehouse> Update(Warehouse warehouse);
    Task Delete(Guid id);
}
