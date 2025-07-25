using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Suppliers;
using wm_be.Helpers;
using wm_be.Services.Suppliers;
using wm_be.Validators.Supplier;

namespace wm_be.Controllers
{
    [Route("api/supplier")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _supplierService.GetAllAsync();
            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var supplier = await _supplierService.GetByIdAsync(id);
            return supplier == null ? NotFound() : Ok(supplier);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSupplierDto dto)
        {
            var validator = new CreateSupplierDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var created = await _supplierService.CreateAsync(dto);
            if (created == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Tạo nhà cung cấp thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<object>.ApiOk(new { created.Id }, "Tạo nhà cung cấp thành công");
        }


        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSupplierDto dto)
        {
            var validator = new UpdateSupplierDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var success = await _supplierService.UpdateAsync(dto);
            if (!success)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật nhà cung cấp thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<string>.ApiOk<string>(string.Empty, "Cập nhật nhà cung cấp thành công");
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _supplierService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
