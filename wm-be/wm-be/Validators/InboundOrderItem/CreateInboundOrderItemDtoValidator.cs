using FluentValidation;
using wm_be.DTOs.InboundOrder;
using System;

namespace wm_be.Validators.InboundOrderItem
{
    public class CreateInboundOrderItemDtoValidator : AbstractValidator<CreateInboundOrderItemDto>
    {
        public CreateInboundOrderItemDtoValidator()
        {
            // Validate InboundOrderId
            RuleFor(x => x.InboundOrderId)
                .NotEmpty()
                .WithMessage("ID đơn nhập kho không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID đơn nhập kho không hợp lệ");

            // Validate ProductId
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("ID sản phẩm không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID sản phẩm không hợp lệ");

            // Validate ZoneId
            RuleFor(x => x.ZoneId)
                .NotEmpty()
                .WithMessage("ID khu vực không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID khu vực không hợp lệ");

            // Validate Quantity
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Số lượng sản phẩm phải lớn hơn 0")
                .LessThanOrEqualTo(1000000)
                .WithMessage("Số lượng sản phẩm không được vượt quá 1,000,000");

            // Validate UnitPrice
            RuleFor(x => x.UnitPrice)
                .GreaterThan(0)
                .WithMessage("Giá đơn vị sản phẩm phải lớn hơn 0")
                .LessThanOrEqualTo(999999999.99m)
                .WithMessage("Giá đơn vị sản phẩm không được vượt quá 999,999,999.99");

            // Validate BatchNumber (optional)
            RuleFor(x => x.BatchNumber)
                .MaximumLength(100)
                .WithMessage("Số lô không được vượt quá 100 ký tự");

            // Validate ExpiryDate
            RuleFor(x => x.WarrantyPeriod)
                .Must(BeValidTimestampOrZero)
                .WithMessage("Ngày hết hạn phải là timestamp hợp lệ hoặc 0 (nếu không có hạn)");

            // Business rule: Nếu có ExpiryDate thì phải là ngày trong tương lai
            RuleFor(x => x)
                .Must(x => x.WarrantyPeriod == 0 || BeInFuture(x.WarrantyPeriod))
                .WithMessage("Ngày hết hạn phải là ngày trong tương lai nếu được nhập");
        }

        private bool BeValidTimestamp(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime.Year >= 1970 && dateTime.Year <= 2100;
            }
            catch
            {
                return false;
            }
        }

        private bool BeValidTimestampOrZero(long timestamp)
        {
            return timestamp == 0 || BeValidTimestamp(timestamp);
        }

        private bool BeInFuture(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime > DateTimeOffset.UtcNow.AddDays(-1); // Cho phép sai lệch 1 ngày
            }
            catch
            {
                return false;
            }
        }
    }
}
