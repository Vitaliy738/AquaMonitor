namespace AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.ValueObject;

public sealed class HydrologicalBalanceActId : Models.ValueObject
{
    public Guid Value { get; }

#pragma warning disable CS8618
    private HydrologicalBalanceActId() { }
#pragma warning restore CS8618
    
    private HydrologicalBalanceActId(Guid value)
    {
        Value = value;
    }

    public static HydrologicalBalanceActId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static HydrologicalBalanceActId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}