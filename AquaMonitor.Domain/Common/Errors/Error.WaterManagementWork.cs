namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class WaterManagementWork
    {
        public static ErrorOr.Error EmptyCode = ErrorOr.Error.Validation(
            code: "WaterManagementWork.EmptyCode",
            description: "Work type code cannot be empty."
        );

        public static ErrorOr.Error EmptyName = ErrorOr.Error.Validation(
            code: "WaterManagementWork.EmptyName",
            description: "The title of the work is required."
        );
    }
}