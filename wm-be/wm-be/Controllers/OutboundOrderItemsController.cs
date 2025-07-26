using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.OutboundOrder;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Validators.InboundOrderItem;
using wm_be.Validators.OutboundOrderItem;

namespace wm_be.Controllers
{
    [Route("api/outbound-order-item")]
    [ApiController]
    public class OutboundOrderItemsController : ControllerBase
    {
        private readonly IOutboundOrderItemService _service;

        public OutboundOrderItemsController(IOutboundOrderItemService service)
        {
            _service = service;
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<List<OutboundOrderItemDto>> GetInboundOrderItems()
        {
            return await _service.GetAllAsync();
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOutboundOrderItem(Guid id)
        {
            var outboundOrderItem = await _service.GetByIdAsync(id);
            if (outboundOrderItem == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy item đơn xuất hàng",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<OutboundOrderItem>.ApiOk(outboundOrderItem, "Lấy thông tin item đơn xuất hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPut("update")]
        public async Task<IActionResult> PutOutboundOrderItem([FromBody] UpdateOutboundOrderItemDto dto)
        {
            var validator = new UpdateOutboundOrderItemDtoValidator();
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
                    message: "Cập nhật item đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<string>.ApiOk<string>(null, "Cập nhật item đơn xuất hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create")]
        public async Task<IActionResult> PostInboundOrderItem([FromBody] CreateOutboundOrderItemDto dto)
        {
            var validator = new CreateOutboundOrderItemDtoValidator();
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
                    message: "Thêm mới item đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InboundOrder>.ApiOk(inboundOrder, "Thêm mới item đơn xuất hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PostOutboundOrderItemWithFile([FromForm] CreateOutboundOrderItemWithFileDto dto)
        {
            var validator = new CreateOutboundOrderItemFromFileDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createFileItemDto = new CreateOutboundOrderWithFileDto
            {
                FileItem = dto.FileItem
            };

            var inboundOrder = await _service.CreateFileAsync(createFileItemDto, dto.OutboundOrderId);
            if (!inboundOrder)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới item đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<bool>.ApiOk(inboundOrder, "Thêm mới item đơn xuất hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteOutboundOrderItem(Guid id)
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
