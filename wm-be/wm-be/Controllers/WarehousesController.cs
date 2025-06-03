using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.Warehouse;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;

        public WarehousesController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        [AllowAnonymous]
        [HttpGet("get-list-warehouse")]
        public async Task<ActionResult<List<ListWarehouseResponseDto>>> List(
            [FromQuery] ListWarehouseRequestDto request
        )
        {
            try
            {
                var result = await _warehouseService.GetListWarehouse(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("get-detail-warehouse")]
        public async Task<ActionResult<DetailWarehouseResponseDto>> Detail(
            [FromQuery] DetailWarehouseRequestDto request
        )
        {
            try
            {
                var result = await _warehouseService.GetDetailWarehouse(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("create-warehouse")]
        public async Task<ActionResult> Create([FromBody] CreateWarehouseRequestDto request)
        {
            try
            {
                if (ModelState.IsValid && request != null)
                {
                    await _warehouseService.CreateWarehouse(request);
                    return Ok(new { message = "Warehouse created successfully" });
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPut("update-warehouse")]
        public async Task<ActionResult> Update([FromBody] UpdateWarehouseRequestDto request)
        {
            try
            {
                if (ModelState.IsValid && request != null)
                {
                    await _warehouseService.UpdateWarehouse(request);
                    return Ok(new { message = "Warehouse updated successfully" });
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpDelete("delete-warehouse")]
        public async Task<ActionResult> Delete([FromQuery] DeleteWarehouseRequestDto request)
        {
            try
            {
                if (ModelState.IsValid && request != null)
                {
                    await _warehouseService.DeleteWarehouse(request);
                    return Ok(new { message = "Warehouse deleted successfully" });
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
