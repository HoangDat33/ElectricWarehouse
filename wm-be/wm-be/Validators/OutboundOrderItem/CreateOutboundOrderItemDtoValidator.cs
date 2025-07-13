using FluentValidation;
using wm_be.DTOs.OutboundOrder;
using System;

namespace wm_be.Validators.OutboundOrderItem
{
    public class CreateOutboundOrderItemDtoValidator : AbstractValidator<CreateOutboundOrderItemDto>
    {
        public CreateOutboundOrderItemDtoValidator()
        {
            // Validate OutboundOrderId
            RuleFor(x => x.OutboundOrderId)
                .NotEmpty().WithMessage("ID phiếu xuất kho không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ID phiếu xuất kho không hợp lệ");

            // Validate ProductId
            RuleFor(x => x.ProductSerialNumber)
                .NotEmpty().WithMessage("Seri sản phẩm không được để trống");

            // Validate ZoneId
            RuleFor(x => x.ZoneId)
                .NotEmpty().WithMessage("ID khu vực không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ID khu vực không hợp lệ");

            // Validate Quantity
            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Số lượng sản phẩm phải lớn hơn 0")
                .LessThanOrEqualTo(1000000).WithMessage("Số lượng sản phẩm không được vượt quá 1,000,000");

        }

        private bool BeValidFutureDateOrNull(DateTime? date)
        {
            if (!date.HasValue) return true;
            return date.Value > DateTime.UtcNow.AddDays(-1);
        }
    }
}
