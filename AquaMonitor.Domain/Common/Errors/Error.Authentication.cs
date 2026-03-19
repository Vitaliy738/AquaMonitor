namespace AquaMonitor.Domain.Common.Errors;

public static partial class Error
{
    public static class Authentication
    {
        public static ErrorOr.Error InvalidCredential = ErrorOr.Error.Validation
        (
            code: "Auth.InvalidCred",
            description: "Invalid credentials."
        );        
        
        public static ErrorOr.Error InvalidPassword = ErrorOr.Error.Unauthorized
        (
            code: "Auth.InvalidCred",
            description: "Invalid credentials."
        );
    }
}