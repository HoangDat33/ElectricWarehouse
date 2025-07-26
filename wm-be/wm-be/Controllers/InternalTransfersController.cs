using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.InternalTransfer;
using wm_be.Services.InternalTransfers;
using wm_be.Helpers;
using wm_be.Constants;
using wm_be.Validators.InternalTransfer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;

namespace wm_be.Controllers
{
    [Route("api/internal-transfer")]
    [ApiController]
    public class InternalTransfersController : ControllerBase
    {
        private readonly IInternalTransferService _service;

        public InternalTransfersController(IInternalTransferService service)
        {
            _service = service;
        }
        [Authorize(Policy = "StaffOrManager")]
        [Authorize(Policy = "StaffOrManager")]
        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IActionResult> GetAll()
        {
            var transfers = await _service.GetAllAsync();
            return Ok(transfers);
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var transfer = await _service.GetByIdAsync(id);
            if (transfer == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy phiếu chuyển nội bộ",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<InternalTransferDto>.ApiOk(transfer, "Lấy thông tin phiếu chuyển nội bộ thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateInternalTransferDto dto)
        {
            var validator = new CreateInternalTransferDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu phiếu chuyển nội bộ không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var result = await _service.CreateAsync(dto);
            if (result == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Tạo phiếu chuyển nội bộ thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InternalTransferDto>.ApiOk(result, "Tạo phiếu chuyển nội bộ thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateInternalTransferDto dto)
        {
            var validator = new UpdateInternalTransferDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu cập nhật không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var result = await _service.UpdateAsync(dto);
            if (result == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật phiếu chuyển nội bộ thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InternalTransferDto>.ApiOk(result, "Cập nhật phiếu chuyển nội bộ thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa phiếu chuyển nội bộ thất bại hoặc không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return NoContent();
        }
    }
}
