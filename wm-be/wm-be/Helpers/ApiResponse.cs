namespace wm_be.Helpers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public object? Errors { get; set; }
        public int? ErrorCode { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message,
            };
        }

        public static ApiResponse<T> Fail(
            string message,
            object? errors = null,
            int? errorCode = null
        )
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
                ErrorCode = errorCode,
            };
        }
    }
}
