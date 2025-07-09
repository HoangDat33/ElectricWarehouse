using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using wm_be.DTOs.Zone;
using wm_be.Helpers;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/zones")]
    [ApiController]
    public class ZonesController : ControllerBase
    {
        private readonly IZonesService _zonesService;

        public ZonesController(IZonesService zonesService)
        {
            _zonesService = zonesService;
        }

        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public async Task<ActionResult<IQueryable<ZoneDto>>> GetAllZones()
        {
            var result = await _zonesService.GetAllZonesAsync();
            return Ok(result);
        }

        [HttpGet("available")]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public async Task<ActionResult<IQueryable<ZoneDto>>> GetAvailableZones()
        {
            var result = await _zonesService.GetAvailableZonesAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public async Task<ActionResult<ZoneDto>> GetZoneById(Guid id)
        {
            var result = await _zonesService.GetZoneByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<ZoneDto>>> CreateZone(
            [FromBody] CreateZoneRequestDto createDto
        )
        {
            var result = await _zonesService.CreateZoneAsync(createDto);
            return ApiResponse<ZoneDto>.Ok(result, "Zone created successfully");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ZoneDto>>> UpdateZone(
            Guid id,
            [FromBody] CreateZoneRequestDto updateDto
        )
        {
            var result = await _zonesService.UpdateZoneAsync(id, updateDto);
            return ApiResponse<ZoneDto>.Ok(result, "Zone updated successfully");
        }

        [HttpPatch("{id}/occupied-capacity")]
        public async Task<ActionResult<ApiResponse<ZoneDto>>> UpdateOccupiedCapacity(
            Guid id,
            [FromBody] UpdateOccupiedCapacityDto updateDto
        )
        {
            var result = await _zonesService.UpdateOccupiedCapacityAsync(id, updateDto);
            return ApiResponse<ZoneDto>.Ok(result, "Zone occupied capacity updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<ZoneDto?>>> DeleteZone(Guid id)
        {
            await _zonesService.DeleteZoneAsync(id);
            return ApiResponse<ZoneDto?>.Ok(null, "Zone deleted successfully");
        }
    }
}
