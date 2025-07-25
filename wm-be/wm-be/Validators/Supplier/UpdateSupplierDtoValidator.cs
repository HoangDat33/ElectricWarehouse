using FluentValidation;
using wm_be.DTOs.Suppliers;

namespace wm_be.Validators.Supplier
{
    public class UpdateSupplierDtoValidator : AbstractValidator<UpdateSupplierDto>
    {
        public UpdateSupplierDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id không được để trống."); // Nếu DTO có Id

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên nhà cung cấp không được để trống.")
                .MaximumLength(100).WithMessage("Tên không được dài quá 100 ký tự.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Số điện thoại không được để trống.")
                .Matches(@"^(\+?\d{9,15}|0\d{9})$").WithMessage("Số điện thoại không hợp lệ.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email không được để trống.")
                .EmailAddress().WithMessage("Email không hợp lệ.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Địa chỉ không được để trống.");

            RuleFor(x => x.ContactPerson)
                .NotEmpty().WithMessage("Người liên hệ không được để trống.");

            RuleFor(x => x.TaxCode)
                .MaximumLength(20).WithMessage("Mã số thuế không được dài quá 20 ký tự.");

            RuleFor(x => x.PersonCode)
                .MaximumLength(20).WithMessage("Mã người đại diện không được dài quá 20 ký tự.");

            RuleFor(x => x.SupplierType)
                .IsInEnum().WithMessage("Loại nhà cung cấp không hợp lệ.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Trạng thái không hợp lệ.");

            RuleFor(x => x.Note)
                .MaximumLength(255).WithMessage("Ghi chú không được dài quá 255 ký tự.");
        }
    }
}
