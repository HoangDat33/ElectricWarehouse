using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.ProductLocation;
using wm_be.Helpers;
using wm_be.Constants;
using wm_be.Services.Interfaces;
using Microsoft.AspNetCore.OData.Query;
using wm_be.Validators.ProductLocation;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductLocationController : ControllerBase
    {
        private readonly IProductLocationService _productLocationService;

        public ProductLocationController(IProductLocationService productLocationService)
        {
            _productLocationService = productLocationService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductLocationRequestDto productLocationDto)
        {
            var validator = new UpdateCreateProductLocationValidator();
            var validationResult = await validator.ValidateAsync(productLocationDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createdProductLocation = await _productLocationService.CreateAsync(productLocationDto);
            if (createdProductLocation == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            return ApiResponse<ProductLocationDto>.ApiOk(createdProductLocation, "Tạo vị trí sản phẩm thành công");
        }

        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IActionResult> GetAll()
        {
            var productLocations = await _productLocationService.GetAllAsync();
            return ApiResponse<List<ProductLocationDto>>.ApiOk(productLocations, "Lấy danh sách vị trí sản phẩm thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var productLocation = await _productLocationService.GetByIdAsync(id);
            if (productLocation == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Vị trí sản phẩm không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<ProductLocationDto>.ApiOk(productLocation, "Lấy thông tin vị trí sản phẩm thành công");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateProductLocationRequestDto productLocationDto)
        {
            var validator = new UpdateCreateProductLocationValidator();
            var validationResult = await validator.ValidateAsync(productLocationDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var updatedProductLocation = await _productLocationService.UpdateAsync(id, productLocationDto);
            if (updatedProductLocation == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Vị trí sản phẩm không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<ProductLocationDto>.ApiOk(updatedProductLocation, "Cập nhật vị trí sản phẩm thành công");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _productLocationService.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không thể xóa vì có ràng buộc",
                    errorCode: ErrorCode.DependencyFailure,
                    statusCode: StatusCodes.Status424FailedDependency
                );
            }

            return ApiResponse<string>.ApiOk("Xóa vị trí sản phẩm thành công");
        }
    }
}