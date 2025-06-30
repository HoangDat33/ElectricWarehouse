using FluentValidation;
using wm_be.DTOs.UserZoneAssignment;

namespace wm_be.Validators.UserZoneAssignment
{
    public class ZoneUnassignmentDtoValidator : AbstractValidator<ZoneUnassignmentDto>
    {
        public ZoneUnassignmentDtoValidator()
        {
            // UserId validation
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("UserId không hợp lệ");

            // ZoneId validation
            RuleFor(x => x.ZoneId)
                .NotEmpty().WithMessage("ZoneId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ZoneId không hợp lệ");
        }
    }
}
