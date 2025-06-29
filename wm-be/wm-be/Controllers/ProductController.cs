using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using wm_be.DTOs.Product;
using wm_be.Helpers;
using wm_be.Constants;
using Humanizer;
using wm_be.Services.Interfaces;
using wm_be.Constants;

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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequestDto productDto)
        {
            if (!ModelState.IsValid)
            var product = await _productService.CreateAsync(productDto);
            if (product == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                    "Dữ liệu không hợp lệ",
                    new { productDto.CategoryId, Error = "Danh mục sai hoặc mã SKU đã tồn tại" },
                    ErrorCode.ValidationFailed
                );
            }

            var product = await _productService.CreateAsync(productDto);
            if (product == null)
            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    "Mã SKU đã tồn tại",
                    new { SKU = productDto.SKU, Error = "Trùng SKU" },
                    ErrorCode.ResourceAlreadyExists
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                );
            }

            return ApiResponse<ProductDto>.ApiOk(product, "Tạo sản phẩm thành công");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return ApiResponse<object>.ApiOk(products, "Lấy danh sách sản phẩm thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Sản phẩm không tồn tại",
                    new { ProductId = id, Error = "Không tìm thấy" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<ProductDto>.ApiOk(product, "Lấy thông tin sản phẩm thành công");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProductDto productDto)
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateProductRequestDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    "Dữ liệu không hợp lệ",
                    ModelState,
                    ErrorCode.ValidationFailed
                );
            }

            var updatedProduct = await _productService.UpdateAsync(id, productDto);
            if (updatedProduct == null)
            {
                return ApiResponse<string>.ApiFail(
                    "Không tìm thấy sản phẩm hoặc mã SKU đã tồn tại",
                    new { ProductId = id, SKU = productDto.SKU, Error = "Không tồn tại hoặc SKU trùng" },
                    ErrorCode.ResourceAlreadyExists
                    "Không tìm thấy sản phẩm, mã SKU đã tồn tại, hoặc danh mục sai",
                    new { ProductId = id, SKU = productDto.SKU, Error = "Không tồn tại, SKU trùng hoặc sai danh mục" },
                    ErrorCode.ResourceAlreadyExists
                );
            }

            return ApiResponse<ProductDto>.ApiOk(updatedProduct, "Cập nhật sản phẩm thành công");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
            {
                return ApiResponse<string>.ApiFail(
                    "Sản phẩm không tồn tại hoặc đã bị xoá trước đó",
                    new { ProductId = id, Error = "Không tìm thấy hoặc đã xoá" },
                    ErrorCode.ResourceNotFound
                );
            }

            return ApiResponse<string>.ApiOk("Xoá sản phẩm thành công");
        }
    }
}
