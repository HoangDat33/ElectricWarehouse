using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Validators.InboundOrderItem;

namespace wm_be.Controllers
{
    [Route("api/inbound-order-item")]
    [ApiController]
    public class InboundOrderItemsController : ControllerBase
    {
        private readonly IInboundOrderItemService _service;

        public InboundOrderItemsController(IInboundOrderItemService service)
        {
            _service = service;
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<List<InboundOrderItemDto>> GetInboundOrderItems()
        {
            return await _service.GetAllAsync();
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInboundOrderItem(Guid id)
        {
            var inboundOrderItem = await _service.GetByIdAsync(id);
            if (inboundOrderItem == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy item đơn nhập hàng",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<InboundOrderItem>.ApiOk(inboundOrderItem, "Lấy thông tin item đơn nhập hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPut("update")]
        public async Task<IActionResult> PutInboundOrderItem([FromBody] UpdateInboundOrderItemDto dto)
        {
            var validator = new UpdateInboundOrderItemDtoValidator();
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
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Cập nhật item đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<string>.ApiOk<string>(null, "Cập nhật item đơn nhập hàng thành công");
        }
        [Authorize(Policy = "StaffOrManager")]
        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create")]
        public async Task<IActionResult> PostInboundOrderItem([FromBody] CreateInboundOrderItemDto dto)
        {
            var validator = new CreateInboundOrderItemDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var inboundOrder = await _service.CreateAsync(dto);
            if (inboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới item đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InboundOrder>.ApiOk(inboundOrder, "Thêm mới item đơn nhập hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PostInboundOrderItemWithFile([FromForm] CreateInboundOrderItemWithFileDto dto)
        {
            var validator = new CreateInboundOrderItemFromFileDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createFileItemDto = new CreateInboundOrderWithFileDto
            {
                FileItem = dto.FileItem
            };

            var inboundOrder = await _service.CreateFileAsync(createFileItemDto, dto.InboundOrderId);
            if (!inboundOrder)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới item đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<bool>.ApiOk(inboundOrder, "Thêm mới item đơn nhập hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteInboundOrderItem(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa item đơn hàng thất bại hoặc không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return NoContent();
        }
    }
}
