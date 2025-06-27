using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.Category;
using wm_be.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : BaseController
    {
        private readonly ICategoriesService _categoriesService;

        public CategoryController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoriesService.GetAllAsync();
            return Success(categories, "Lấy danh sách danh mục thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _categoriesService.GetByIdAsync(id);
            if (category == null)
                return NotFoundError("Danh mục không tồn tại");

            return Success(category, "Lấy thông tin danh mục thành công");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDto categoryDto)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ", ModelState);

            var createdCategory = await _categoriesService.CreateAsync(categoryDto);
            if (createdCategory == null)
                return Error("Danh mục cha không hợp lệ");

            return Success(createdCategory, "Tạo danh mục thành công");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateCategoryRequestDto categoryDto)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ", ModelState);

            var updatedCategory = await _categoriesService.UpdateAsync(id, categoryDto);
            if (updatedCategory == null)
                return NotFoundError("Không tìm thấy danh mục");

            return Success(updatedCategory, "Cập nhật danh mục thành công");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _categoriesService.DeleteAsync(id);
            if (!result)
                return Error("Không thể xoá danh mục. Danh mục không tồn tại hoặc đang được sử dụng.");

            return Success("Xoá danh mục thành công");
        }
    }
}
