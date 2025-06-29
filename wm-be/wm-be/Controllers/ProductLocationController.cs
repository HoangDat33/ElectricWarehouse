using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.ProductLocation;
using wm_be.Helpers;
using wm_be.Repositories.Interfaces;
using wm_be.Constants;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using wm_be.Services.Interfaces;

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
            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                );
            }

            var createdProductLocation = await _productLocationService.CreateAsync(productLocationDto);
            if (createdProductLocation == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Sản phẩm hoặc vùng kho không hợp lệ",
                    new { ProductId = productLocationDto.ProductId, ZoneId = productLocationDto.ZoneId, Error = "Không tìm thấy sản phẩm hoặc vùng kho" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<ProductLocationDto>.ApiOk(createdProductLocation, "Tạo vị trí sản phẩm thành công");
        }

        [HttpGet]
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
                    "Vị trí sản phẩm không tồn tại",
                    new { ProductLocationId = id, Error = "Không tìm thấy" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<ProductLocationDto>.ApiOk(productLocation, "Lấy thông tin vị trí sản phẩm thành công");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateProductLocationRequestDto productLocationDto)
        {
            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                );
            }

            var updatedProductLocation = await _productLocationService.UpdateAsync(id, productLocationDto);
            if (updatedProductLocation == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Không tìm thấy vị trí sản phẩm",
                    new { ProductLocationId = id, Error = "Không tồn tại" },
                    ErrorCode.ResourceNotFound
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
                    "Không thể xóa vị trí sản phẩm. Vị trí không tồn tại hoặc đang được sử dụng.",
                    new { ProductLocationId = id, Error = "Không tồn tại hoặc có phụ thuộc" },
                    ErrorCode.DependencyFailure
                );
            }

            return ApiResponse<string>.ApiOk("Xóa vị trí sản phẩm thành công");
        }
    }
}