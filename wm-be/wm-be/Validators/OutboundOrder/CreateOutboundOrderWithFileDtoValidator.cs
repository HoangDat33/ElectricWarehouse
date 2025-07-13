using FluentValidation;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Validators.OutboundOrder
{
    public class CreateOutboundOrderWithFileDtoValidator : AbstractValidator<CreateOutboundOrderWithFileDto>
    {
        public CreateOutboundOrderWithFileDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Mã đơn nhập kho không được để trống.")
                .MaximumLength(50).WithMessage("Mã đơn nhập kho không được vượt quá 50 ký tự.");

            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("Nhà cung cấp không được để trống.");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Tổng giá trị đơn hàng phải lớn hơn hoặc bằng 0.");

            RuleFor(x => x.ShippedDate)
                .Must(BeValidTimestamp).WithMessage("Ngày giao hàng không hợp lệ.")
                .Must(BeInFuture).WithMessage("Ngày giao hàng phải là hôm nay hoặc trong tương lai.");

            RuleFor(x => x.ShippingAddress)
                .NotEmpty().WithMessage("Địa chỉ giao hàng không được để trống.")
                .MaximumLength(100).WithMessage("Địa chỉ giao hàng không được vượt quá 50 ký tự.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái phiếu nhập không hợp lệ.");

            RuleFor(x => x.CreatedById)
                .NotEmpty().WithMessage("Người tạo đơn không được để trống.");

            RuleFor(x => x.ApprovedById)
                .NotEqual(Guid.Empty).WithMessage("ID người duyệt không hợp lệ")
                .When(x => x.ApprovedById.HasValue);
            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage("Ghi chú không được vượt quá 500 ký tự.")
                .When(x => !string.IsNullOrWhiteSpace(x.Note));

            RuleFor(x => x.FileItem)
                .NotNull().WithMessage("File sản phẩm đính kèm không được để trống.")
                .Must(BeValidFileType).WithMessage("Định dạng file không được hỗ trợ.")
                .Must(f => f.Length <= 5 * 1024 * 1024).WithMessage("Kích thước file không được vượt quá 5MB.");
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

        private bool BeValidFileType(IFormFile file)
        {
            var allowedExtensions = new[] { ".xlsx", ".xls", ".csv" };
            var fileName = file?.FileName;

            if (string.IsNullOrWhiteSpace(fileName)) return false;

            var extension = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
            return Array.Exists(allowedExtensions, ext => ext == extension);
        }
    }
}
