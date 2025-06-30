using FluentValidation;
using wm_be.DTOs.Category;

namespace wm_be.Validators.Category
{
    public class UpdateCreateCategoryDtoValidator : AbstractValidator<CreateCategoryRequestDto>
    {
        public UpdateCreateCategoryDtoValidator()
        {
            // Tên không được rỗng và giới hạn 100 ký tự
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên danh mục không được để trống")
                .MaximumLength(100).WithMessage("Tên danh mục không được vượt quá 100 ký tự");

            // Mô tả không bắt buộc nhưng nếu có thì giới hạn 500 ký tự
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Mô tả không được vượt quá 500 ký tự")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            // ParentId là optional, nhưng nếu có giá trị thì không được là Guid.Empty
            RuleFor(x => x.ParentId)
                .Must(id => id == null || id != Guid.Empty)
                .WithMessage("ParentId không hợp lệ");
        }
    }
}
