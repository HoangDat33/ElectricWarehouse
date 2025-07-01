using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using wm_be.DTOs.Product;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Constants;
using Microsoft.AspNetCore.OData.Query;
using Humanizer;
using wm_be.Validators.Product;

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

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateProductRequestDto productDto)
        {
            var validator = new CreateProductDtoValidator();
            var validationResult = await validator.ValidateAsync(productDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var product = await _productService.CreateAsync(productDto);
            if (product == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Mã SKU đã tồn tại hoặc danh mục sai",
                    errorCode: ErrorCode.Duplicated,
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            return ApiResponse<ProductDto>.ApiOk(product, "Tạo sản phẩm thành công");
        }

        [HttpGet("list")]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return ApiResponse<object>.ApiOk(products, "Lấy danh sách sản phẩm thành công");
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Sản phẩm không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<ProductDto>.ApiOk(product, "Lấy thông tin sản phẩm thành công");
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateProductRequestDto productDto)
        {
            var validator = new UpdateProductDtoValiodator();
            var validationResult = await validator.ValidateAsync(productDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var updatedProduct = await _productService.UpdateAsync(productDto);
            if (updatedProduct == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy sản phẩm, mã SKU đã tồn tại hoặc danh mục sai!",
                    errorCode: ErrorCode.Duplicated,
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            return ApiResponse<ProductDto>.ApiOk(updatedProduct, "Cập nhật sản phẩm thành công");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Sản phẩm không tồn tại hoặc đã bị xoá trước đó",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<string>.ApiOk("Xoá sản phẩm thành công");
        }
    }
}