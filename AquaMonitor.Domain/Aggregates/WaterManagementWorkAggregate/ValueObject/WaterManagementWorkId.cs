namespace AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;

public sealed class WaterManagementWorkId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private WaterManagementWorkId() { }
#pragma warning restore CS8618

    private WaterManagementWorkId(Guid value)
    {
        Value = value;
    }

    public static WaterManagementWorkId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static WaterManagementWorkId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}