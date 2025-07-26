using Microsoft.AspNetCore.Mvc;
using wm_be.DTOs.InternalTransfer;
using wm_be.Services.InternalTransferItems;
using wm_be.Helpers;
using wm_be.Constants;
using wm_be.Validators.InternalTransfer;
using wm_be.DTOs.InboundOrder;
using wm_be.Validators.InboundOrderItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;

namespace wm_be.Controllers
{
    [Route("api/internal-transfer-item")]
    [ApiController]
    public class InternalTransferItemsController : ControllerBase
    {
        private readonly IInternalTransferItemService _service;

        public InternalTransferItemsController(IInternalTransferItemService service)
        {
            _service = service;
        }

        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("by-transfer/{transferId}")]
        public async Task<IActionResult> GetByTransferId(Guid transferId)
        {
            var items = await _service.GetByTransferIdAsync(transferId);
            return ApiResponse<List<InternalTransferItemDto>>.ApiOk(items, "Lấy danh sách item theo phiếu thành công");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy item chuyển nội bộ",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<InternalTransferItemDto>.ApiOk(item, "Lấy thông tin item chuyển nội bộ thành công");
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateInternalTransferItemDto dto)
        {
            var validator = new CreateInternalTransferItemDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var item = await _service.CreateAsync(dto);
            if (item == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới item chuyển nội bộ thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InternalTransferItemDto>.ApiOk(item, "Thêm mới item chuyển nội bộ thành công");
        }

        [HttpPost("create-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PostInboundOrderItemWithFile([FromForm] CreateInternalTransferItemWithFileDto dto)
        {
            var validator = new CreateInternalTransferWithFileDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createFileItemDto = new CreateInternalTransferItemWithFileDto
            {
                FileItem = dto.FileItem
            };

            var inboundOrder = await _service.CreateFileAsync(createFileItemDto, dto.InternalTransferId);
            if (!inboundOrder)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới item chuyển nội bộ thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<bool>.ApiOk(inboundOrder, "Thêm mới item đơn chuyển nội bộ thành công");
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateInternalTransferItemDto dto)
        {
            var validator = new UpdateInternalTransferItemDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var result = await _service.UpdateAsync(dto);
            if (result == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật item thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InternalTransferItemDto>.ApiOk(result, "Cập nhật item thành công");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa item thất bại hoặc không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return NoContent();
        }
    }
}
