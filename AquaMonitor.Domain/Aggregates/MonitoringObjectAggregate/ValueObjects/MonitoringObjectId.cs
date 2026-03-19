namespace AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;

public sealed class MonitoringObjectId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private MonitoringObjectId() { }
#pragma warning restore CS8618

    private MonitoringObjectId(Guid value)
    {
        Value = value;
    }

    public static MonitoringObjectId CreateUnique()
    {
        return new(Guid.NewGuid());
    }

    public static MonitoringObjectId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}