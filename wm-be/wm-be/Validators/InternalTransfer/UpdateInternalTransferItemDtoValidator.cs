using FluentValidation;
using wm_be.DTOs.InternalTransfer;

namespace wm_be.Validators.InternalTransfer
{
    public class UpdateInternalTransferItemDtoValidator : AbstractValidator<UpdateInternalTransferItemDto>
    {
        public UpdateInternalTransferItemDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id không được để trống.");

            RuleFor(x => x.ProductSerialNumber)
                .NotEmpty().WithMessage("Sản phẩm không được để trống.");

            RuleFor(x => x.FormZoneID)
                .NotEmpty().WithMessage("Khu vực xuất hàng không được để trống.");

            RuleFor(x => x.ToZoneID)
                .NotEmpty().WithMessage("Khu vực nhận hàng không được để trống.")
                .NotEqual(x => x.FormZoneID).WithMessage("Khu vực nhận không được trùng với khu vực xuất.");

            RuleFor(x => x.ItemNote)
                .MaximumLength(255).WithMessage("Ghi chú không được dài quá 255 ký tự.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái không hợp lệ.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Số lượng phải lớn hơn 0.");
        }
    }
}
