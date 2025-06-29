using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.Repositories.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Repositories.Implementations;

public class ZonesRepository : IZonesRepository
{
    private readonly WarehouseManagementDbContext _context;

    public ZonesRepository(WarehouseManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Zone?> CreateZoneAsync(Zone zone)
    {
        _context.Zones.Add(zone);
        await _context.SaveChangesAsync();
        return zone;
    }

    public async Task DeleteZoneAsync(Zone zone)
    {
        zone.DeletedAt = DateTime.Now;
        zone.Status = RecordStatus.Inactive;
        _context.Zones.Update(zone);
        await _context.SaveChangesAsync();
    }

    public async Task<IQueryable<Zone>> GetAllZonesAsync()
    {
        return await Task.FromResult(_context.Zones.Where(z => z.Status == RecordStatus.Active));
    }

    public async Task<Zone?> GetZoneByIdAsync(Guid id)
    {
        return await _context
            .Zones.Where(z => z.Status == RecordStatus.Active)
            .FirstOrDefaultAsync(z => z.Id == id);
    }

    public async Task<Zone?> UpdateZoneAsync(Zone zone)
    {
        _context.Entry(zone).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return zone;
    }
}
