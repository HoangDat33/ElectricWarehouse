using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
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
using wm_be.Validators.InboundOrderItem;
using wm_be.Validators.OutboundOrder;
using wm_be.Validators.OutboundOrderItem;

namespace wm_be.Controllers
{
    [Route("api/outbound-order")]
    [ApiController]
    public class OutboundOrdersController : ControllerBase
    {
        private readonly IOutboundOrderService _service;
        private readonly IOutboundOrderItemService _serviceItem;
        private readonly IMapper _mapper;
        private readonly ILogger<OutboundOrdersController> _logger;
        public OutboundOrdersController(IOutboundOrderService service, IOutboundOrderItemService serviceItem, IMapper mapper, ILogger<OutboundOrdersController> logger)
        {
            _service = service;
            _serviceItem = serviceItem;
            _mapper = mapper;
            _logger = logger;
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IQueryable<OutboundOrder>> GetInboundOrders()
        {
            return await _service.GetAllAsync();
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet("for-customer/{customerId}")]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IQueryable<OutboundOrder>> GetInboundOrdersForCustomer(Guid customerId)
        {
            return await _service.GetForCustomerAsync(customerId);
        }

        [Authorize(Policy = "StaffOrManager")]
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

        [Authorize(Policy = "StaffOrManager")]
        [HttpPut("update")]
        public async Task<IActionResult> PutOutboundOrder([FromBody] UpdateOutboundOrderDto dto)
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

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create")]
        public async Task<IActionResult> PostOutboundOrder([FromBody] CreateOutboundOrderDto dto)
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

            // Item
            var validatorItem = new CreateOutboundOrderItemDtoValidator();
            var createItemDto = new CreateOutboundOrderItemDto
            {
                OutboundOrderId = inboundOrder.Id,
                ProductSerialNumber = dto.ProductSerialNumber,
                ZoneId = dto.ZoneId,
                Quantity = dto.Quantity,
            };

            var validationItemResult = await validatorItem.ValidateAsync(createItemDto);
            if (!validationItemResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu thành phần đơn hàng không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }
            var outboundOrderItem = await _serviceItem.CreateAsync(createItemDto);
            if (outboundOrderItem == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            var outboundOrderDto = _mapper.Map<OutboundOrderDto>(inboundOrder);

            return ApiResponse<OutboundOrder>.ApiOk(outboundOrderDto, "Thêm mới đơn xuất hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PostOutboundOrderWithFile([FromForm] CreateOutboundOrderWithFileDto dto)
        {
            var validator = new CreateOutboundOrderWithFileDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu đơn hàng không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createInboundOrderDto = new CreateOutboundOrderDto
            {
                Code = dto.Code,
                CustomerId  = dto.CustomerId,
                TotalAmount = dto.TotalAmount,
                ShippingAddress = dto.ShippingAddress,
                ShippedDate = dto.ShippedDate,
                Note = dto.Note,
                Status = dto.Status,
                CreatedById = dto.CreatedById,
                ApprovedById = dto.ApprovedById,
            };

            var outboundOrder = await _service.CreateAsync(createInboundOrderDto);
            if (outboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            // Thêm item từ file
            var inboundOrderItem = await _serviceItem.CreateFileAsync(dto, outboundOrder.Id);
            if (!inboundOrderItem)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn xuất hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            var outboundOrderDto = _mapper.Map<OutboundOrderDto>(outboundOrder);
            return ApiResponse<OutboundOrderDto>.ApiOk(outboundOrderDto, "Thêm mới đơn xuất hàng thành công");
        }


        [Authorize(Policy = "StaffOrManager")]
        [HttpDelete("delete/{id}")]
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
