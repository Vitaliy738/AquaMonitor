namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class IndustryBranch
    {
        public static ErrorOr.Error EmptyCode = ErrorOr.Error.Validation(
            code: "IndustryBranch.EmptyCode",
            description: "KVED code cannot be empty."
        );

        public static ErrorOr.Error EmptyName = ErrorOr.Error.Validation(
            code: "IndustryBranch.EmptyName",
            description: "Name cannot be empty."
        );
    }
}