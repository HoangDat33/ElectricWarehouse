using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using wm_be.Databases.Models;
using wm_be.DTOs.Product;
using wm_be.Repositories.Interfaces;
using wm_be.Mappings;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var product = await _productService.GetAllAsync();
            return Ok(product);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID([FromRoute] Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequestDto productDto)
        {
            var productModel = productDto.ToProductFromCreatDto();
            await _productService.CreateAsync(productModel);
            return CreatedAtAction(
                nameof(GetByID),
                new { id = productModel.Id },
                productModel
            );
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] ProductDto updateDto
        )
        {
            var productModel = await _productService.UpdateAsync(id, updateDto);
            if (productModel == null)
            {
                return NotFound();
            }
            return Ok(productModel);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var stockModel = await _productService.DeleteAsync(id);
            if (stockModel == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
