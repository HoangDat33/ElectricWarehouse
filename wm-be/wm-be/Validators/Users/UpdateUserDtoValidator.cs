using FluentValidation;
using wm_be.DTOs.Users;

namespace wm_be.Validators.Users
{
    public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id không được để trống");

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Email không đúng định dạng")
                .When(x => !string.IsNullOrEmpty(x.Email));

            RuleFor(x => x.FullName)
                .MaximumLength(50).WithMessage("Tên không được dài quá 50 ký tự")
                .When(x => !string.IsNullOrEmpty(x.FullName));

            RuleFor(x => x.Phone)
                .Length(10).WithMessage("Số điện thoại phải có đúng 10 số")
                .Matches(@"^\d{10}$").WithMessage("Số điện thoại chỉ được chứa chữ số")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.Role)
                .NotEqual(Guid.Empty).WithMessage("Vai trò không hợp lệ")
                .When(x => x.Role != Guid.Empty);
        }
    }
}
