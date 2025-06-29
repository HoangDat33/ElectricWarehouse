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
        [EnableQuery(PageSize = 20, MaxTop = 100)] // OData query
        public IQueryable<InboundOrder> GetInboundOrders()
        {
            return _context.InboundOrders.Include(i => i.Supplier);
        }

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
                    message: "Xóa đơn hàng thất bại hoặc không tồn tại",
                    errorCode: ErrorCode.NotFound,
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            return NoContent();
        }
    }
}
