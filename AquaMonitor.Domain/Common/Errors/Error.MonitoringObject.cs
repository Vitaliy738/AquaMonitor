namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class MonitoringObject
    {
        public static ErrorOr.Error EmptyName = ErrorOr.Error.Validation(
            code: "MonitoringObject.EmptyName",
            description: "Name cannot be empty."
        );

        public static ErrorOr.Error EmptyStationCode = ErrorOr.Error.Validation(
            code: "MonitoringObject.EmptyStationCode",
            description: "Station code cannot be empty."
        );
        
        public static ErrorOr.Error EmptyKatottgCode = ErrorOr.Error.Validation(
            code: "MonitoringObject.EmptyKatottgCode",
            description: "KATOTTG code cannot be empty."
        );
        
        // Валідація GeoLocation та SurfaceArea має бути інкапсульована всередині їхніх власних Value Objects.
    }
}