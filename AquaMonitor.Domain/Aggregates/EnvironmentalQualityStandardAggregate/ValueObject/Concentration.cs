using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;

public sealed class Concentration : Models.ValueObject
{
    public double ValueMicrograms { get; }
    
#pragma warning disable CS8618
    private Concentration() { }
#pragma warning restore CS8618

    private Concentration(double valueMicrograms)
    {
        ValueMicrograms = valueMicrograms;
    }

    public static ErrorOr<Concentration> FromMicrograms(double value)
    {
        if (value < 0)
        {
            return Error.Validation(
                code: "Concentration.NegativeValue",
                description: "Concentration cannot be negative.");
        }

        return new Concentration(value);
    }

    public static ErrorOr<Concentration> FromMilligrams(double value)
    {
        if (value < 0)
        {
            return Error.Validation(
                code: "Concentration.NegativeValue",
                description: "Concentration cannot be negative.");
        }

        return new Concentration(value * 1000);
    }
    
    public override IEnumerable<object> GetEqualityComponents() 
    { 
        yield return ValueMicrograms; 
    }
}