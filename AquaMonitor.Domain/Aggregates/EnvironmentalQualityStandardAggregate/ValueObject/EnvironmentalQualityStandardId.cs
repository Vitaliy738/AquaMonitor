namespace AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;

public sealed class EnvironmentalQualityStandardId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private EnvironmentalQualityStandardId() { }
#pragma warning restore CS8618

    private EnvironmentalQualityStandardId(Guid value)
    {
        Value = value;
    }

    public static EnvironmentalQualityStandardId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static EnvironmentalQualityStandardId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}