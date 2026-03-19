namespace AquaMonitor.Domain.Common.Errors;

public static partial class Error
{
    public static class RiverBasin
    {
        public static ErrorOr.Error EmptyCode = ErrorOr.Error.Validation(
            code: "RiverBasin.EmptyCode",
            description: "Code cannot be empty."
        );

        public static ErrorOr.Error EmptyName = ErrorOr.Error.Validation(
            code: "RiverBasin.EmptyName",
            description: "Name cannot be empty."
        );
        
        public static ErrorOr.Error Duplicate = ErrorOr.Error.Conflict(
            code: "RiverBasin.Duplicate",
            description: "River basin with the specified name or code already exists."
        );
    }
}