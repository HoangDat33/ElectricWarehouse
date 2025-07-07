using FluentValidation;
using wm_be.DTOs.ProductLocation;

namespace wm_be.Validators.ProductLocation
{
    public class UpdateProductLocationValidator : AbstractValidator<UpdateProductLocationRequestDto>
    {
        public UpdateProductLocationValidator()
        {
            // Validate ProductId
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ProductId không hợp lệ");

            // Validate ZoneIds
            RuleFor(x => x.ZoneId)
                .NotEmpty().WithMessage("ZoneId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ZoneId không hợp lệ");
        }
    }
}
