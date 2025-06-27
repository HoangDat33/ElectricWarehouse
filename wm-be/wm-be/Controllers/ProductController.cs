using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using wm_be.DTOs.Product;
using wm_be.Services.Interfaces;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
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
                return Error("Dữ liệu không hợp lệ", ModelState);

            var product = await _productService.CreateAsync(productDto);
            if (product == null)
                return Error("Mã SKU đã tồn tại");

            return Success(product, "Tạo sản phẩm thành công");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Success(products, "Lấy danh sách sản phẩm thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFoundError("Sản phẩm không tồn tại");

            return Success(product, "Lấy thông tin sản phẩm thành công");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProductDto productDto)
        {
            if (!ModelState.IsValid)
                return Error("Dữ liệu không hợp lệ", ModelState);

            var updatedProduct = await _productService.UpdateAsync(id, productDto);
            if (updatedProduct == null)
                return Error("Không tìm thấy sản phẩm hoặc mã SKU đã tồn tại");

            return Success(updatedProduct, "Cập nhật sản phẩm thành công");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
                return NotFoundError("Sản phẩm không tồn tại hoặc đã bị xoá trước đó");

            return Success("Xoá sản phẩm thành công");
        }
    }
}
