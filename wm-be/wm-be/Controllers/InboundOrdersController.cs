using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using wm_be.Validators.InboundOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;
using wm_be.Validators.InboundOrderItem;
using AutoMapper;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Controllers
{
    [Route("api/inbound-order")]
    [ApiController]
    public class InboundOrdersController : ControllerBase
    {
        private readonly IInboundOrderService _service;
        private readonly IInboundOrderItemService _serviceItem;
        private readonly IMapper _mapper;
        private readonly ILogger<InboundOrdersController> _logger;

        public InboundOrdersController(IInboundOrderService service, IInboundOrderItemService serviceItem, IMapper mapper, ILogger<InboundOrdersController> logger)
        {
            _service = service;
            _serviceItem = serviceItem;
            _mapper = mapper;
            _logger = logger;
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IQueryable<InboundOrder>> GetInboundOrders()
        {
            return await _service.GetAllAsync();
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpGet("for-supplier/{supplierId}")]
        [EnableQuery(PageSize = 20, MaxTop = 100)]
        public async Task<IQueryable<InboundOrder>> GetInboundOrdersForSupplier(Guid supplierId)
        {
            return await _service.GetAllForSupplierAsync(supplierId);
        }


        [Authorize(Policy = "StaffOrManager")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInboundOrder(Guid id)
        {
            var inboundOrder = await _service.GetByIdAsync(id);
            if (inboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy đơn nhập hàng",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return ApiResponse<InboundOrder>.ApiOk(inboundOrder, "Lấy thông tin đơn nhập hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPut("update")]
        public async Task<IActionResult> PutInboundOrder([FromBody] UpdateInboundOrderDto dto)
        {
            var validator = new UpdateInboundOrderDtoValidator();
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
                    message: "Cập nhật đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            return ApiResponse<string>.ApiOk<string>(null, "Cập nhật đơn nhập hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create")]
        public async Task<IActionResult> PostInboundOrder([FromBody] CreateInboundOrderDto dto)
        {
            var validator = new CreateInboundOrderDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu đơn hàng không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var inboundOrder = await _service.CreateAsync(dto);
            if (inboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            var validatorItem = new CreateInboundOrderItemDtoValidator();
            var createItemDto = new CreateInboundOrderItemDto
            {
                InboundOrderId = inboundOrder.Id,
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
            var inboundOrderItem = await _serviceItem.CreateAsync(createItemDto);
            if (inboundOrderItem == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            var inboundOrderDto = _mapper.Map<InboundOrderDto>(inboundOrder);
            return ApiResponse<InboundOrderDto>.ApiOk(inboundOrderDto, "Thêm mới đơn nhập hàng thành công");
        }


        [Authorize(Policy = "StaffOrManager")]
        [HttpPost("create-from-file")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> PostInboundOrderWithFile([FromForm] CreateInboundOrderWithFileDto dto)
        {
            var validator = new CreateInboundOrderFromFileDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu đơn hàng không hợp lệ",
                    errorCode: ErrorCode.ValidationError,
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var createInboundOrderDto = new CreateInboundOrderDto
            {
                Code = dto.Code,
                SupplierId = dto.SupplierId,
                TotalAmount = dto.TotalAmount,
                ExpectedDate = dto.ExpectedDate,
                ReceivedDate = dto.ReceivedDate,
                Note = dto.Note,
                Status = dto.Status,
                CreatedById = dto.CreatedById,
                ApprovedById = dto.ApprovedById,
            };

            var inboundOrder = await _service.CreateAsync(createInboundOrderDto);
            if (inboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            // Thêm item từ file
            var inboundOrderItem = await _serviceItem.CreateFileAsync(dto, inboundOrder.Id);
            _logger.LogInformation("✅ CreateFileAsync result: {Result}", inboundOrderItem);
            if (!inboundOrderItem)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn nhập hàng thất bại",
                    errorCode: ErrorCode.ServerError,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }

            var inboundOrderDto = _mapper.Map<InboundOrderDto>(inboundOrder);
            return ApiResponse<InboundOrderDto>.ApiOk(inboundOrderDto, "Thêm mới đơn nhập hàng thành công");
        }

        [Authorize(Policy = "StaffOrManager")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteInboundOrder(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa đơn hàng thất bại hoặc không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return NoContent();
        }
    }
}
