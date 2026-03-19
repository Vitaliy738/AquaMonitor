namespace AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit.ValueObject;

public sealed class PermitLimitId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private PermitLimitId() { }
#pragma warning restore CS8618

    private PermitLimitId(Guid value)
    {
        Value = value;
    }

    public static PermitLimitId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static PermitLimitId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}