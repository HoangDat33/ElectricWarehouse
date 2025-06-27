using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.Category;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Constants;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                );
            }

            var createdCategory = await _categoriesService.CreateAsync(categoryDto);
            if (createdCategory == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Danh mục cha không hợp lệ hoặc danh mục đã tồn tại",
                    new { ParentId = categoryDto.ParentId, Error = "Không tìm thấy danh mục cha hoặc bị trùng" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<CategoryDto>.ApiOk(createdCategory, "Tạo danh mục thành công");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoriesService.GetAllAsync();
            return ApiResponse<List<CategoryDto>>.ApiOk(categories, "Lấy danh sách danh mục thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _categoriesService.GetByIdAsync(id);
            if (category == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Danh mục không tồn tại",
                    new { CategoryId = id, Error = "Không tìm thấy" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<CategoryDto>.ApiOk(category, "Lấy thông tin danh mục thành công");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateCategoryRequestDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                );
            }

            var updatedCategory = await _categoriesService.UpdateAsync(id, categoryDto);
            if (updatedCategory == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Không tìm thấy danh mục",
                    new { CategoryId = id, Error = "Không tồn tại" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<CategoryDto>.ApiOk(updatedCategory, "Cập nhật danh mục thành công");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _categoriesService.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    "Không thể xoá danh mục. Danh mục không tồn tại hoặc đang được sử dụng.",
                    new { CategoryId = id, Error = "Không tồn tại hoặc có phụ thuộc" },
                    ErrorCode.DependencyFailure
                );
            }

            return ApiResponse<string>.ApiOk("Xoá danh mục thành công");
        }
    }
}
