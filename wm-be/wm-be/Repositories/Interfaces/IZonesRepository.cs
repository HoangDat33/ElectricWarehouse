using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using wm_be.Databases.Models;

namespace wm_be.Repositories.Interfaces;

public interface IZonesRepository
{
    Task<IQueryable<Zone>> GetAllZonesAsync();
    Task<Zone?> GetZoneByIdAsync(Guid id);
    Task<Zone?> CreateZoneAsync(Zone zone);
    Task<Zone?> UpdateZoneAsync(Zone zone);
    Task DeleteZoneAsync(Zone zone);
}
