using FluentValidation;
using wm_be.DTOs.InboundOrder;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Validators.InboundOrder
{
    public class CreateInboundOrderWithFileDtoValidator : AbstractValidator<CreateInboundOrderWithFileDto>
    {
        public CreateInboundOrderWithFileDtoValidator()
        {
            
        }

        private bool BeValidTimestamp(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime.Year >= 1970 && dateTime.Year <= 2100;
            }
            catch { return false; }
        }

        private bool BeValidTimestampOrZero(long timestamp) =>
            timestamp == 0 || BeValidTimestamp(timestamp);

        private bool BeInFuture(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime > DateTimeOffset.UtcNow.AddDays(-1); // cho phép chênh lệch nhỏ
            }
            catch { return false; }
        }
    }
}
