using FluentValidation;
using wm_be.DTOs.InternalTransfer;

namespace wm_be.Validators.InternalTransfer
{
    public class UpdateInternalTransferDtoValidator : AbstractValidator<UpdateInternalTransferDto>
    {
        public UpdateInternalTransferDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id không được để trống.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Mã chuyển nội bộ không được để trống.")
                .MaximumLength(50).WithMessage("Mã chuyển không được dài quá 50 ký tự.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái không hợp lệ.");

            RuleFor(x => x.TransferDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Ngày chuyển không được lớn hơn ngày hiện tại.");

            RuleFor(x => x.Note)
                .MaximumLength(255).WithMessage("Ghi chú không được dài quá 255 ký tự.");

            RuleFor(x => x.CreatedByID)
                .NotEmpty().WithMessage("Người tạo không được để trống.");

            When(x => x.ApprovedBy.HasValue, () =>
            {
                RuleFor(x => x.ApprovedAt)
                    .NotNull().WithMessage("Ngày duyệt không được để trống nếu đã chọn người duyệt.");
            });
        }
    }
}
