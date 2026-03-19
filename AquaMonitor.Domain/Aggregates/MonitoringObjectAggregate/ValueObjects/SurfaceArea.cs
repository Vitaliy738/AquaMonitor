using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;

public sealed class SurfaceArea : Models.ValueObject
{
    public double ValueSquareKm { get; }

#pragma warning disable CS8618
    private SurfaceArea() { }
#pragma warning restore CS8618

    private SurfaceArea(double valueSquareKm)
    {
        ValueSquareKm = valueSquareKm;
    }

    public static ErrorOr<SurfaceArea> FromSquareKilometers(double value)
    {
        if (value < 0)
        {
            return Error.Validation(
                code: "SurfaceArea.NegativeValue",
                description: "The surface area cannot be negative.");
        }

        return new SurfaceArea(value);
    }

    public static ErrorOr<SurfaceArea> FromHectares(double value)
    {
        if (value < 0)
        {
            return Error.Validation(
                code: "SurfaceArea.NegativeValue",
                description: "The surface area cannot be negative.");
        }

        return new SurfaceArea(value * 0.01);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return ValueSquareKm;
    }
}