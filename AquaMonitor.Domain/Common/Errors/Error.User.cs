using ErrorOr;

namespace AquaMonitor.Domain.Common.Errors;

public static partial class Error
{
    public static class User
    {
        public static ErrorOr.Error DuplicateEmail = ErrorOr.Error.Conflict
        (
            code: "User.DuplicateEmail", 
            description: "Email is already in use."
        );
    }
}