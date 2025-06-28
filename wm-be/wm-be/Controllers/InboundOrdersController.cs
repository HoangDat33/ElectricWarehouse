using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wm_be.Constants;
using wm_be.Databases.Models;
using wm_be.DTOs.Auth;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.Users;
using wm_be.Helpers;
using wm_be.Services.Interfaces;
using static wm_be.Databases.Models.Enums;
using wm_be.Validators.Users;
using wm_be.Validators.InboundOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;

namespace wm_be.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InboundOrdersController : ControllerBase
    {
        private readonly WarehouseManagementDbContext _context;
        private readonly IInboundOrderService _service;
        public InboundOrdersController(WarehouseManagementDbContext context, IInboundOrderService service)
        {
            _context = context;
            _service = service;
        }

        [HttpGet]
        [EnableQuery(PageSize = 20, MaxTop = 100)] // Kích hoạt OData query
        public IQueryable<InboundOrder> GetInboundOrders()
        {
            return _context.InboundOrders;
        }

        [HttpGet("{id}")]
        [EnableQuery]
        public async Task<ActionResult<InboundOrder>> GetInboundOrder([FromODataUri] Guid id)
        {
            var inboundOrder = await _context.InboundOrders.FirstOrDefaultAsync(x => x.Id == id);

            if (inboundOrder == null)
            {
                return NotFound(ApiResponse<string>.ApiFail(
                    message: "Không tìm thấy đơn nhập hàng",
                    errors: null,
                    code: ErrorCode.NotFound
                ));
            }

            return Ok(inboundOrder);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Staff,Manager")]
        public async Task<IActionResult> PutInboundOrder([FromBody] UpdateInboundOrderDto dto)
        {
            var validator = new UpdateInboundOrderDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errors: validationResult.Errors.Select(e => new {
                        Field = e.PropertyName,
                        Error = e.ErrorMessage
                    }),
                    code: ErrorCode.ValidationError
                );
            }
            var result = await _service.UpdateAsync(dto);
            if (!result)
            {
                ApiResponse<string>.ApiFail(
                    message: "Cập nhật đơn nhập hàng thất bại",
                    errors: dto,
                    code: ErrorCode.ServerError
                );
            }

            return StatusCode(201, ApiResponse<CreateInboundOrderDto>.Ok(null, "Cập nhật đơn nhập hàng thành công"));
        }

        [HttpPost]
        [Authorize(Policy = "Staff,Manager")]
        public async Task<IActionResult> PostInboundOrder([FromBody] CreateInboundOrderDto dto)
        {
            var validator = new CreateInboundOrderDtoValidator();
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Dữ liệu không hợp lệ",
                    errors: validationResult.Errors.Select(e => new {
                        Field = e.PropertyName,
                        Error = e.ErrorMessage
                    }),
                    code: ErrorCode.ValidationError
                );
            }
            var inboundOrder = await _service.CreateAsync(dto);
            if (inboundOrder == null)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Thêm mới đơn nhập hàng thất bại",
                    errors: dto,
                    code: ErrorCode.ServerError
                );
            }

            return ApiResponse<InboundOrder>.ApiOk(inboundOrder, "Thêm mới đơn nhập hàng thành công");
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Staff,Manager")]
        public async Task<IActionResult> DeleteInboundOrder(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
            {
                return ApiResponse<string>.ApiFail(
                    message: "Xóa đơn hàng thất bại",
                    errors: null,
                    code: ErrorCode.BadRequest
                );
            }
            return NoContent();
        }
    }
}
