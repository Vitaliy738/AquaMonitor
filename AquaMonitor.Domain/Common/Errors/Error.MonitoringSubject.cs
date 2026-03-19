namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class MonitoringSubject
    {
        public static ErrorOr.Error EmptyName = ErrorOr.Error.Validation(
            code: "MonitoringSubject.EmptyName",
            description: "Legal name cannot be empty."
        );

        public static ErrorOr.Error EmptyKatottgCode = ErrorOr.Error.Validation(
            code: "MonitoringSubject.EmptyKatottgCode",
            description: "KATOTTG code cannot be empty."
        );
        
        // Валідація EdrpouCode та EmailAddress має бути інкапсульована в їхніх Value Objects
    }
}