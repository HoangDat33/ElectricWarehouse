using FluentValidation;
using wm_be.DTOs.InboundOrder;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Validators.InboundOrder
{
    public class CreateInboundOrderDtoValidator : AbstractValidator<CreateInboundOrderDto>
    {
        public CreateInboundOrderDtoValidator()
        {
            #region Code
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Mã đơn nhập kho không được để trống")
                .MaximumLength(50).WithMessage("Mã đơn nhập kho không được vượt quá 50 ký tự")
                .Matches(@"^[A-Za-z0-9_-]+$").WithMessage("Mã đơn nhập kho chỉ được chứa chữ cái, số, dấu gạch dưới và dấu gạch ngang");
            #endregion

            #region SupplierId
            RuleFor(x => x.SupplierId)
                .NotEmpty().WithMessage("ID nhà cung cấp không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ID nhà cung cấp không hợp lệ");
            #endregion

            #region TotalAmount
            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("Tổng giá trị đơn hàng phải lớn hơn 0")
                .LessThanOrEqualTo(999_999_999.99).WithMessage("Tổng giá trị đơn hàng không được vượt quá 999,999,999.99");
            #endregion

            #region ExpectedDate
            RuleFor(x => x.ExpectedDate)
                .GreaterThan(0).WithMessage("Ngày dự kiến nhập hàng không hợp lệ")
                .Must(BeValidTimestamp).WithMessage("Ngày dự kiến nhập hàng phải là timestamp hợp lệ")
                .Must(BeInFuture).WithMessage("Ngày dự kiến nhập hàng phải là ngày trong tương lai");
            #endregion

            #region ReceivedDate
            RuleFor(x => x.ReceivedDate)
                .Must(BeValidTimestampOrZero).WithMessage("Ngày nhận hàng thực tế phải là timestamp hợp lệ hoặc 0");

            RuleFor(x => x)
                .Must(x => x.ReceivedDate == 0 || x.ReceivedDate >= x.ExpectedDate)
                .WithMessage("Ngày nhận hàng thực tế không được sớm hơn ngày dự kiến")
                .When(x => x.ReceivedDate > 0);
            #endregion

            #region Note
            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage("Ghi chú không được vượt quá 500 ký tự");
            #endregion

            #region Status
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái đơn nhập kho không hợp lệ");
            #endregion

            #region CreatedById
            RuleFor(x => x.CreatedById)
                .NotEmpty().WithMessage("ID người tạo không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ID người tạo không hợp lệ");
            #endregion

            #region ApprovedById
            RuleFor(x => x.ApprovedById)
                .NotEqual(Guid.Empty).WithMessage("ID người duyệt không hợp lệ")
                .When(x => x.ApprovedById.HasValue);

            //RuleFor(x => x.ApprovedById)
            //    .NotNull().WithMessage("Phải có người duyệt khi trạng thái là đã duyệt")
            //    .When(x => x.Status == TransferStatus.Approved);

            //RuleFor(x => x.Status)
            //    .NotEqual(TransferStatus.Pending).WithMessage("Trạng thái không thể là Pending khi đã có người duyệt")
            //    .When(x => x.ApprovedById.HasValue);
            #endregion

            #region Product
            RuleFor(x => x.ProductSerialNumber)
                .NotEmpty().WithMessage("Số serial sản phẩm không được để trống")
                .MaximumLength(100).WithMessage("Số serial không được vượt quá 100 ký tự");

            RuleFor(x => x.ZoneId)
                .NotEqual(Guid.Empty).WithMessage("Khu vực lưu trữ không hợp lệ");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Số lượng sản phẩm phải lớn hơn 0");
            #endregion
        }

        private bool BeValidTimestamp(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime.Year >= 1970 && dateTime.Year <= 2100;
            }
            catch { return false; }
        }

        private bool BeValidTimestampOrZero(long timestamp) =>
            timestamp == 0 || BeValidTimestamp(timestamp);

        private bool BeInFuture(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime > DateTimeOffset.UtcNow.AddDays(-1); // cho phép chênh lệch nhỏ
            }
            catch { return false; }
        }
    }
}
