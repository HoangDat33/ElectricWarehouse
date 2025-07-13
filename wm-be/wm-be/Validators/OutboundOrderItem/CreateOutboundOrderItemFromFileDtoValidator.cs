using FluentValidation;
using wm_be.DTOs.OutboundOrder;

namespace wm_be.Validators.OutboundOrderItem
{
    public class CreateOutboundOrderItemFromFileDtoValidator : AbstractValidator<CreateOutboundOrderItemWithFileDto>
    {
        public CreateOutboundOrderItemFromFileDtoValidator()
        {
            RuleFor(x => x.OutboundOrderId)
                .NotEmpty().WithMessage("Mã đơn hàng không được để trống.");

            RuleFor(x => x.FileItem)
                .NotNull().WithMessage("File sản phẩm đính kèm không được để trống.")
                .Must(BeValidFileType).WithMessage("Định dạng file không được hỗ trợ.")
                .Must(f => f.Length <= 5 * 1024 * 1024).WithMessage("Kích thước file không được vượt quá 5MB.");
        }
        private bool BeValidFileType(IFormFile file)
        {
            var allowedExtensions = new[] { ".xlsx", ".xls", ".csv" };
            var fileName = file?.FileName;

            if (string.IsNullOrWhiteSpace(fileName)) return false;

            var extension = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
            return Array.Exists(allowedExtensions, ext => ext == extension);
        }
    }
}
