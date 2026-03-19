using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;

public sealed class GeoLocation : Models.ValueObject
{
    public double Latitude { get; }
    public double Longitude { get; }
    
#pragma warning disable CS8618
    private GeoLocation() { }
#pragma warning restore CS8618

    private GeoLocation(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public static ErrorOr<GeoLocation> Create(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
        {
            return Error.Validation(
                code: "GeoLocation.InvalidLatitude",
                description: "Latitude must be between -90 and 90 degrees.");
        }

        if (longitude < -180 || longitude > 180)
        {
            return Error.Validation(
                code: "GeoLocation.InvalidLongitude",
                description: "Longitude must be between -180 and 180 degrees.");
        }

        return new GeoLocation(latitude, longitude);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }
    
    public override string ToString() => $"{Latitude}, {Longitude}";
}