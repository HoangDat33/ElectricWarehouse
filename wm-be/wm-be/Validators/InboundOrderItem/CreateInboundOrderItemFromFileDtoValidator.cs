using FluentValidation;
using wm_be.DTOs.InboundOrder;
using System;

namespace wm_be.Validators.InboundOrderItem
{
    public class CreateInboundOrderFromFileDtoValidator : AbstractValidator<CreateInboundOrderWithFileDto>
    {
        public CreateInboundOrderFromFileDtoValidator()
        {
          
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

        private bool BeValidTimestampOrZero(long timestamp)
        {
            return timestamp == 0 || BeValidTimestamp(timestamp);
        }

        private bool BeInFuture(long timestamp)
        {
            try
            {
                var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
                return dateTime > DateTimeOffset.UtcNow.AddDays(-1); // Cho phép sai lệch 1 ngày
            }
            catch
            {
                return false;
            }
        }
    }
}
