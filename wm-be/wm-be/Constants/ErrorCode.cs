namespace wm_be.Constants
{
    public enum ErrorCode
    {
        // ======= General =======
        Unknown = 0,
        ServerError = 1000,
        ValidationFailed = 1001,
        Unauthorized = 1002,
        Forbidden = 1003,
        NotFound = 1004,
        BadRequest = 1005,
        Conflict = 1006,
        TooManyRequests = 1007,

        // ======= Auth & User =======
        InvalidCredentials = 2000,
        AccountLocked = 2001,
        TokenExpired = 2002,
        TokenInvalid = 2003,
        PermissionDenied = 2004,
        UserNotFound = 2005,
        EmailAlreadyExists = 2006,
        ValidationError = 2007,
        Duplicated = 2008,

        // ======= Resource / Business Logic =======
        ResourceNotFound = 3000,
        ResourceAlreadyExists = 3001,
        OperationNotAllowed = 3002,
        OperationFailed = 3003,
        DependencyFailure = 3004,
        ExitItemInItem = 3005,

        // ======= Database / Storage =======
        DbUpdateFailed = 4000,
        DbConnectionFailed = 4001,
        DbConcurrencyConflict = 4002,
        DbRecordNotFound = 4003,

        // ======= External services =======
        ExternalServiceError = 5000,
        Timeout = 5001,
        ServiceUnavailable = 5002,
        None = 5003,
    }
}
