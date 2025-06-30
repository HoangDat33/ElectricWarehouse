using FluentValidation;
using wm_be.DTOs.ProductLocation;

namespace wm_be.Validators.ProductLocation
{
    public class UpdateCreateProductLocationValidator : AbstractValidator<CreateProductLocationRequestDto>
    {
        public UpdateCreateProductLocationValidator()
        {
            // Validate ProductId
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ProductId không hợp lệ");

            // Validate ZoneId
            RuleFor(x => x.ZoneId)
                .NotEmpty().WithMessage("ZoneId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ZoneId không hợp lệ");

            // Validate Quantity
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Số lượng phải lớn hơn hoặc bằng 0");
        }
    }
}
