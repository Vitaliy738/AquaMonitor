namespace AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord.ValueObject;

public sealed class WaterUsageRecordId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private WaterUsageRecordId() { }
#pragma warning restore CS8618

    private WaterUsageRecordId(Guid value)
    {
        Value = value;
    }

    public static WaterUsageRecordId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static WaterUsageRecordId Create(Guid value)
    {
        return new(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}