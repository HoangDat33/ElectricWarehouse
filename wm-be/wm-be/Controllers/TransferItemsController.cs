using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using wm_be.Databases.Models;
using wm_be.Services.InternalTransferItems;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalTransferItemsController : ControllerBase
    {
        private readonly IInternalTransferItemService _service;

        public InternalTransferItemsController(IInternalTransferItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("transfer/{transferId}")]
        public async Task<IActionResult> GetByTransferId(Guid transferId)
        {
            var items = await _service.GetByTransferIdAsync(transferId);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InternalTransferItem item)
        {
            var created = await _service.CreateAsync(item);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] InternalTransferItem updated)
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
