namespace AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;

public sealed class WaterUsageReportId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private WaterUsageReportId() { }
#pragma warning restore CS8618

    private WaterUsageReportId(Guid value)
    {
        Value = value;
    }

    public static WaterUsageReportId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static WaterUsageReportId Create(Guid value)
    {
        return new(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}