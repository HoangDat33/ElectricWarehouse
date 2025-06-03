using System;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.Warehouse;
using wm_be.Repositories.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Repositories.Implementations;

public class WarehouseRepository : BaseRepository, IWarehouseRepository
{
    public WarehouseRepository(WarehouseManagementDbContext context)
        : base(context) { }

    public async Task<Warehouse> GetById(Guid id)
    {
        var warehouse = await context
            .Warehouses.Include(w => w.Manager)
            .Include(w => w.Staffs)
            .Include(w => w.Zones)
            .FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt == null);

        if (warehouse == null)
            throw new Exception("Warehouse not found");

        return warehouse;
    }

    public async Task<List<Warehouse>> GetList(ListWarehouseRequestDto request)
    {
        var query = context
            .Warehouses.Include(w => w.Manager)
            .Include(w => w.Staffs)
            .Include(w => w.Zones)
            .Where(w => w.DeletedAt == null);

        if (request.Id.HasValue)
            query = query.Where(w => w.Id == request.Id.Value);

        if (!string.IsNullOrEmpty(request.Name))
            query = query.Where(w => w.Name.Contains(request.Name));

        if (!string.IsNullOrEmpty(request.Address))
            query = query.Where(w => w.Address.Contains(request.Address));

        if (request.ManageById.HasValue)
            query = query.Where(w => w.ManageById == request.ManageById.Value);

        if (!string.IsNullOrEmpty(request.Status))
            query = query.Where(w => w.Status.ToString() == request.Status);

        if (!string.IsNullOrEmpty(request.TotalCapacityFrom))
            query = query.Where(w => w.TotalCapacity >= double.Parse(request.TotalCapacityFrom));

        if (!string.IsNullOrEmpty(request.TotalCapacityTo))
            query = query.Where(w => w.TotalCapacity <= double.Parse(request.TotalCapacityTo));

        if (!string.IsNullOrEmpty(request.CurrentCapacityFrom))
            query = query.Where(w =>
                w.CurrentCapacity >= double.Parse(request.CurrentCapacityFrom)
            );

        if (!string.IsNullOrEmpty(request.CurrentCapacityTo))
            query = query.Where(w => w.CurrentCapacity <= double.Parse(request.CurrentCapacityTo));

        var page = request.Page ?? 1;
        var limit = request.Limit ?? 10;
        var skip = (page - 1) * limit;

        return await query.Skip(skip).Take(limit).ToListAsync();
    }

    public async Task<Warehouse> Create(Warehouse warehouse)
    {
        var user =
            await context.Users.FindAsync(warehouse.ManageById)
            ?? throw new Exception("User not found");

        warehouse.Status = RecordStatus.Active;
        warehouse.CreatedAt = DateTime.Now;
        warehouse.UpdatedAt = DateTime.Now;

        await context.Warehouses.AddAsync(warehouse);
        await context.SaveChangesAsync();
        return warehouse;
    }

    public async Task<Warehouse> Update(Warehouse warehouse)
    {
        var existingWarehouse = await context
            .Warehouses.Include(w => w.Manager)
            .Include(w => w.Staffs)
            .Include(w => w.Zones)
            .FirstOrDefaultAsync(w => w.Id == warehouse.Id && w.DeletedAt == null);

        if (existingWarehouse == null)
            throw new Exception("Warehouse not found");

        var user =
            await context.Users.FindAsync(warehouse.ManageById)
            ?? throw new Exception("User not found");

        existingWarehouse.Name = warehouse.Name;
        existingWarehouse.Address = warehouse.Address;
        existingWarehouse.TotalCapacity = warehouse.TotalCapacity;
        existingWarehouse.CurrentCapacity = warehouse.CurrentCapacity;
        existingWarehouse.ManageById = warehouse.ManageById;
        existingWarehouse.UpdatedAt = DateTime.Now;

        await context.SaveChangesAsync();
        return existingWarehouse;
    }

    public async Task Delete(Guid id)
    {
        var warehouse = await context
            .Warehouses.Include(w => w.Zones)
            .FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt == null);

        if (warehouse == null)
            throw new Exception("Warehouse not found");

        if (warehouse.Zones != null && warehouse.Zones.Any())
            throw new Exception(
                "Cannot delete warehouse with existing zones. Please delete or reassign zones first."
            );

        warehouse.DeletedAt = DateTime.Now;
        warehouse.Status = RecordStatus.Inactive;
        await context.SaveChangesAsync();
    }
}
