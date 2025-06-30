using FluentValidation;
using wm_be.DTOs.UserZoneAssignment;

namespace wm_be.Validators.UserZoneAssignment
{
    public class ZoneAssignmentDtoValidator : AbstractValidator<ZoneAssignmentDto>
    {
        public ZoneAssignmentDtoValidator()
        {
            // UserId
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("UserId không hợp lệ");

            // ZoneId
            RuleFor(x => x.ZoneId)
                .NotEmpty().WithMessage("ZoneId không được để trống")
                .NotEqual(Guid.Empty).WithMessage("ZoneId không hợp lệ");

            // AssignedById
            RuleFor(x => x.AssignedById)
                .NotEmpty().WithMessage("AssignedById không được để trống")
                .NotEqual(Guid.Empty).WithMessage("AssignedById không hợp lệ");

            // StartDate
            RuleFor(x => x.StartDate)
                .GreaterThan(0).WithMessage("StartDate phải là timestamp hợp lệ")
                .Must(BeValidTimestamp).WithMessage("StartDate không hợp lệ");

            // EndDate
            RuleFor(x => x.EndDate)
                .GreaterThan(0).WithMessage("EndDate phải là timestamp hợp lệ")
                .Must(BeValidTimestamp).WithMessage("EndDate không hợp lệ");

            // StartDate <= EndDate
            RuleFor(x => x)
                .Must(x => x.EndDate >= x.StartDate)
                .WithMessage("EndDate không được nhỏ hơn StartDate");

            // Note
            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage("Note không được vượt quá 500 ký tự");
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
    }
}
