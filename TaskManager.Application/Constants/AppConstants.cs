namespace TaskManager.Application.Constants;

public static class AppConstants
{
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    public static class ErrorCodes
    {
        public const string EmailAlreadyExists = "AUTH_EMAIL_EXISTS";
        public const string InvalidCredentials = "AUTH_INVALID_CREDENTIALS";
        public const string InvalidRefreshToken = "AUTH_INVALID_REFRESH_TOKEN";
        public const string TaskNotFound = "TASK_NOT_FOUND";
        public const string ForbiddenAccess = "TASK_FORBIDDEN_ACCESS";
        public const string ValidationError = "VALIDATION_ERROR";
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
    }
}