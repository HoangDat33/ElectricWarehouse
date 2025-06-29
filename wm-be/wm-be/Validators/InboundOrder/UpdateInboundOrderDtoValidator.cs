using FluentValidation;
using wm_be.DTOs.InboundOrder;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Validators.InboundOrder
{
    public class UpdateInboundOrderDtoValidator : AbstractValidator<UpdateInboundOrderDto>
    {
        public UpdateInboundOrderDtoValidator()
        {
            // Validate Code
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Mã đơn nhập kho không được để trống")
                .MaximumLength(50)
                .WithMessage("Mã đơn nhập kho không được vượt quá 50 ký tự")
                .Matches(@"^[A-Za-z0-9_-]+$")
                .WithMessage("Mã đơn nhập kho chỉ được chứa chữ cái, số, dấu gạch dưới và dấu gạch ngang");

            // Validate SupplierId
            RuleFor(x => x.SupplierId)
                .NotEmpty()
                .WithMessage("ID nhà cung cấp không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID nhà cung cấp không hợp lệ");

            // Validate TotalAmount
            RuleFor(x => x.TotalAmount)
                .GreaterThan(0)
                .WithMessage("Tổng giá trị đơn hàng phải lớn hơn 0")
                .LessThanOrEqualTo(999999999.99)
                .WithMessage("Tổng giá trị đơn hàng không được vượt quá 999,999,999.99");

            // Validate ExpectedDate
            RuleFor(x => x.ExpectedDate)
                .GreaterThan(0)
                .WithMessage("Ngày dự kiến nhập hàng không hợp lệ")
                .Must(BeValidTimestamp)
                .WithMessage("Ngày dự kiến nhập hàng phải là timestamp hợp lệ")
                .Must(BeInFuture)
                .WithMessage("Ngày dự kiến nhập hàng phải là ngày trong tương lai");

            // Validate ReceivedDate (có thể là 0 nếu chưa nhận)
            RuleFor(x => x.ReceivedDate)
                .Must(BeValidTimestampOrZero)
                .WithMessage("Ngày nhận hàng thực tế phải là timestamp hợp lệ hoặc 0");

            // Validate ReceivedDate vs ExpectedDate khi ReceivedDate > 0
            RuleFor(x => x)
                .Must(x => x.ReceivedDate == 0 || x.ReceivedDate >= x.ExpectedDate)
                .WithMessage("Ngày nhận hàng thực tế không được sớm hơn ngày dự kiến")
                .When(x => x.ReceivedDate > 0);

            // Validate Note (optional)
            RuleFor(x => x.Note)
                .MaximumLength(500)
                .WithMessage("Ghi chú không được vượt quá 500 ký tự");

            // Validate Status
            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Trạng thái đơn nhập kho không hợp lệ");

            // Validate CreatedById
            RuleFor(x => x.CreatedById)
                .NotEmpty()
                .WithMessage("ID người tạo không được để trống")
                .NotEqual(Guid.Empty)
                .WithMessage("ID người tạo không hợp lệ");

            // Validate ApprovedById (nullable)
            RuleFor(x => x.ApprovedById)
                .NotEqual(Guid.Empty)
                .WithMessage("ID người duyệt không hợp lệ")
                .When(x => x.ApprovedById.HasValue);

            // Business rule: Nếu status là Approved thì phải có ApprovedById
            RuleFor(x => x.ApprovedById)
                .NotNull()
                .WithMessage("Phải có người duyệt khi trạng thái là đã duyệt")
                .When(x => x.Status == TransferStatus.Approved);

            // Business rule: Nếu có ApprovedById thì status không được là Pending
            RuleFor(x => x.Status)
                .NotEqual(TransferStatus.Pending)
                .WithMessage("Trạng thái không thể là Pending khi đã có người duyệt")
                .When(x => x.ApprovedById.HasValue);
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
