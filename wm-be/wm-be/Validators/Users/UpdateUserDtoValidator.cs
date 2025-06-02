using FluentValidation; // Thư viện validator DTO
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
                .NotEmpty().WithMessage("Email là bắt buộc")
                .EmailAddress().WithMessage("Email không đúng định dạng");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Họ không được để trống")
                .MaximumLength(50).WithMessage("Họ không được dài quá 50 ký tự");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Tên không được để trống")
                .MaximumLength(50).WithMessage("Tên không được dài quá 50 ký tự");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Số điện thoại là bắt buộc")
                .MaximumLength(10).WithMessage("Số điện thoại không được dài quá 10 số");

            RuleFor(x => x.Avatar)
                .NotEmpty().WithMessage("Avatar không được để trống");
        }
    }

}
