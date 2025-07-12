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
using wm_be.Validators.InboundOrder;
using wm_be.Validators.OutboundOrder;

namespace wm_be.Controllers
{
    [Route("api/outbound-order")]
    [ApiController]
    public class OutboundOrdersController : ControllerBase
    {
        private readonly IOutboundOrderService _service;

        public OutboundOrdersController(IOutboundOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IQueryable<OutboundOrder>> GetInboundOrders()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOutboundOrder(Guid id)
        {
            var outboundOrder = await _service.GetByIdAsync(id);
            if (outboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy đơn xuất hàng",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<OutboundOrder>.ApiOk(outboundOrder, "Lấy thông tin đơn xuất hàng thành công");
        }

        [HttpPut("update")]
        [Authorize(Policy = "Staff,Manager")]
        public async Task<IActionResult> PutInboundOrder([FromBody] UpdateOutboundOrderDto dto)
        {
            var validator = new UpdateOutboundOrderDtoValidator();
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
                    message: "Cập nhật đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<string>.ApiOk<string>(null, "Cập nhật đơn nhập hàng thành công");
        }

        [HttpPost("create")]
        [Authorize(Policy = "Staff,Manager")]
        public async Task<IActionResult> PostInboundOrder([FromBody] CreateOutboundOrderDto dto)
        {
            var validator = new CreateOutboundOrderDtoValidator();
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
                    message: "Thêm mới đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<InboundOrder>.ApiOk(inboundOrder, "Thêm mới đơn xuất hàng thành công");
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Policy = "Staff,Manager")]
        public async Task<IActionResult> DeleteOutboundOrder(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa đơn xuất hàng thất bại hoặc không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return NoContent();
        }
    }
}
