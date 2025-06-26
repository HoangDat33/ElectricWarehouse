using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using wm_be.Databases.Models;
using wm_be.Services.InternalTransfers;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalTransfersController : ControllerBase
    {
        private readonly IInternalTransferService _service;

        public InternalTransfersController(IInternalTransferService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transfers = await _service.GetAllAsync();
            return Ok(transfers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var transfer = await _service.GetByIdAsync(id);
            return transfer == null ? NotFound() : Ok(transfer);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InternalTransfer transfer)
        {
            var result = await _service.CreateAsync(transfer);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] InternalTransfer updated)
        {
            var result = await _service.UpdateAsync(id, updated);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }

}
