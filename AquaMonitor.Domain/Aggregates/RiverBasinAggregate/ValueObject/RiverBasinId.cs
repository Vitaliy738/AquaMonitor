namespace AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;

public sealed class RiverBasinId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private RiverBasinId() { }
#pragma warning restore CS8618

    private RiverBasinId(Guid value)
    {
        Value = value;
    }

    public static RiverBasinId CreateUnique()
    {
        return new(Guid.NewGuid());
    }

    public static RiverBasinId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}