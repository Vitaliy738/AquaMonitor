namespace AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;

public sealed class PollutantId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private PollutantId() { }
#pragma warning restore CS8618

    private PollutantId(Guid value)
    {
        Value = value;
    }

    public static PollutantId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static PollutantId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}