using FluentValidation;
using wm_be.DTOs.Product;

namespace wm_be.Validators.Product
{
    public class CreateUpdateProductDtoValidator : AbstractValidator<CreateProductRequestDto>
    {
        public CreateUpdateProductDtoValidator()
        {
            // SKU
            RuleFor(x => x.SKU)
                .NotEmpty().WithMessage("Mã SKU không được để trống")
                .MaximumLength(50).WithMessage("Mã SKU không được vượt quá 50 ký tự");

            // Name
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tên sản phẩm không được để trống")
                .MaximumLength(200).WithMessage("Tên sản phẩm không được vượt quá 200 ký tự");

            // Description
            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Mô tả sản phẩm không được vượt quá 1000 ký tự")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));

            // Price
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Giá sản phẩm phải lớn hơn hoặc bằng 0")
                .LessThanOrEqualTo(999999999.99m).WithMessage("Giá sản phẩm không được vượt quá 999,999,999.99");

            // CategoryId
            RuleFor(x => x.CategoryId)
                .NotEqual(Guid.Empty).WithMessage("Danh mục sản phẩm không hợp lệ");

            // Unit
            RuleFor(x => x.Unit)
                .NotEmpty().WithMessage("Đơn vị tính không được để trống")
                .MaximumLength(50).WithMessage("Đơn vị tính không được vượt quá 50 ký tự");

            // Barcode
            RuleFor(x => x.Barcode)
                .MaximumLength(100).WithMessage("Mã vạch không được vượt quá 100 ký tự")
                .When(x => !string.IsNullOrWhiteSpace(x.Barcode));

            // ExpiryDate: Nếu có, phải là ngày tương lai (nếu sản phẩm có hạn dùng)
            RuleFor(x => x.ExpiryDate)
                .Must(date => date == null || date > DateTime.UtcNow)
                .WithMessage("Ngày hết hạn phải là ngày trong tương lai")
                .When(x => x.ExpiryDate.HasValue);
        }
    }
}
