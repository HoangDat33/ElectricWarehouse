using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.Category;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Constants;
using Microsoft.AspNetCore.OData.Query;
using wm_be.Validators.Category;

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

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDto categoryDto)
        {
            var validator = new CreateCategoryDtoValidator();
            var validationResult = await validator.ValidateAsync(categoryDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createdCategory = await _categoriesService.CreateAsync(categoryDto);
            if (createdCategory == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Danh mục cha không hợp lệ hoặc danh mục đã tồn tại",
                    errorCode: ErrorCode.Duplicated,
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            return ApiResponse<CategoryDto>.ApiOk(createdCategory, "Tạo danh mục thành công");
        }
        [HttpGet("list")]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoriesService.GetAllAsync();
            return ApiResponse<List<CategoryDto>>.ApiOk(categories, "Lấy danh sách danh mục thành công");
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _categoriesService.GetByIdAsync(id);
            if (category == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Danh mục không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<CategoryDto>.ApiOk(category, "Lấy thông tin danh mục thành công");
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateCategoryRequestDto categoryDto)
        {
            var validator = new UpdateCategoryDtoValidator();
            var validationResult = await validator.ValidateAsync(categoryDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var updatedCategory = await _categoriesService.UpdateAsync(categoryDto);
            if (updatedCategory == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy danh mục",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<CategoryDto>.ApiOk(updatedCategory, "Cập nhật danh mục thành công");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _categoriesService.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không thể xoá danh mục. Danh mục không tồn tại hoặc đang được sử dụng.",
                    errorCode: ErrorCode.DependencyFailure,
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            return ApiResponse<string>.ApiOk("Xoá danh mục thành công");
        }
    }
}
