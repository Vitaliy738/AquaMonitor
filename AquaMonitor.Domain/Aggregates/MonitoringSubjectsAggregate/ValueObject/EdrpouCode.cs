using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;

public sealed class EdrpouCode : Models.ValueObject
{
    public string Value { get; }
    
#pragma warning disable CS8618
    private EdrpouCode() { }
#pragma warning restore CS8618

    private EdrpouCode(string value)
    {
        Value = value;
    }

    public static ErrorOr<EdrpouCode> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || (value.Length != 8 && value.Length != 10) || !value.All(char.IsDigit))
        {
            return Error.Validation(
                code: "EdrpouCode.InvalidFormat",
                description: "The EDRPOU or RNOKPP must contain exactly 8 or 10 digits.");
        }

        return new EdrpouCode(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents() 
    { 
        yield return Value; 
    }
}