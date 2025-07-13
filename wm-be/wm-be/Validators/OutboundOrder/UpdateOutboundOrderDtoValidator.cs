using FluentValidation;
using wm_be.DTOs.OutboundOrder;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Validators.OutboundOrder
{
    public class UpdateOutboundOrderDtoValidator : AbstractValidator<UpdateOutboundOrderDto>
    {
        public UpdateOutboundOrderDtoValidator()
        {
            // Validate Id
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("ID đơn xuất kho không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID đơn xuất kho không hợp lệ");

            // Validate Code
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Mã đơn xuất kho không được để trống")
                .MaximumLength(50)
                .WithMessage("Mã đơn xuất kho không được vượt quá 50 ký tự")
                .Matches(@"^[A-Za-z0-9_-]+$")
                .WithMessage("Mã đơn xuất kho chỉ được chứa chữ cái, số, dấu gạch dưới và dấu gạch ngang");

            // Validate CustomerId
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage("ID khách hàng không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID khách hàng không hợp lệ");

            // Validate TotalAmount
            RuleFor(x => x.TotalAmount)
                .GreaterThan(0)
                .WithMessage("Tổng giá trị đơn hàng phải lớn hơn 0")
                .LessThanOrEqualTo(999999999.99)
                .WithMessage("Tổng giá trị đơn hàng không được vượt quá 999,999,999.99");

            // Validate ShippingAddress
            RuleFor(x => x.ShippingAddress)
                .NotEmpty()
                .WithMessage("Địa chỉ giao hàng không được để trống")
                .MaximumLength(500)
                .WithMessage("Địa chỉ giao hàng không được vượt quá 500 ký tự");

            // Validate ShippedDate
            RuleFor(x => x.ShippedDate)
                .Must(BeValidTimestampOrZero)
                .WithMessage("Ngày giao hàng phải là timestamp hợp lệ hoặc 0");

            // Business rule: Nếu đã giao hàng thì ngày giao phải là ngày hợp lệ
            RuleFor(x => x)
                .Must(x => x.ShippedDate == 0 || BeValidTimestamp(x.ShippedDate))
                .WithMessage("Ngày giao hàng không hợp lệ nếu đã được nhập");

            // Validate Note (optional)
            RuleFor(x => x.Note)
                .MaximumLength(500)
                .WithMessage("Ghi chú không được vượt quá 500 ký tự");

            // Validate Status
            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Trạng thái đơn xuất kho không hợp lệ");

            //// Validate ApprovedById (nullable)
            //RuleFor(x => x.ApprovedById)
            //    .NotEqual(Guid.Empty)
            //    .WithMessage("ID người duyệt không hợp lệ")
            //    .When(x => x.ApprovedById.HasValue);

            //// Business rule: Nếu status là Approved thì phải có ApprovedById
            //RuleFor(x => x.ApprovedById)
            //    .NotNull()
            //    .WithMessage("Phải có người duyệt khi trạng thái là đã duyệt")
            //    .When(x => x.Status == TransferStatus.Approved);

            // Business rule: Nếu đã có ApprovedById thì Status không được là Pending
            //RuleFor(x => x.Status)
            //    .NotEqual(TransferStatus.Pending)
            //    .WithMessage("Trạng thái không thể là Pending khi đã có người duyệt")
            //    .When(x => x.ApprovedById.HasValue);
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
    }
}
