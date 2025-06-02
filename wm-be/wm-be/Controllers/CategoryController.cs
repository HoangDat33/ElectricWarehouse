using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.Category;
using wm_be.DTOs.Product;
using wm_be.Mappings;
using wm_be.Services.Implementations;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoriesService _categoriesService;
        public CategoryController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var category = await _categoriesService.GetAllAsync();
            return Ok(category);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID([FromRoute] Guid id)
        {
            var category = await _categoriesService.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDto categoryDto)
        {
            var categoryModel = categoryDto.ToCategoryFromCreateDto();
            await _categoriesService.CreateAsync(categoryModel);
            return CreatedAtAction(
                nameof(GetByID),
                new { id = categoryModel.Id },
                categoryModel
            );
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] CategoryDto updateDto
        )
        {
            var categoryModel = await _categoriesService.UpdateAsync(id, updateDto);
            if (categoryModel == null)
            {
                return NotFound();
            }
            return Ok(categoryModel);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var categoriesModel = await _categoriesService.DeleteAsync(id);
            if (categoriesModel == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
