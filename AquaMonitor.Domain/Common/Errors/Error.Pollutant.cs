namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class Pollutant
    {
        public static ErrorOr.Error EmptyName = ErrorOr.Error.Validation(
            code: "Pollutant.EmptyName",
            description: "The name of the substance cannot be empty."
        );

        public static ErrorOr.Error EmptyCasNumber = ErrorOr.Error.Validation(
            code: "Pollutant.EmptyCasNumber",
            description: "The CAS number cannot be empty."
        );
        
        public static ErrorOr.Error EmptyStateCode = ErrorOr.Error.Validation(
            code: "Pollutant.EmptyStateCode",
            description: "The state reporting code cannot be empty."
        );
    }
}