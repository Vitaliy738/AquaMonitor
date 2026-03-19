namespace AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.Entity.ValueObject;

public sealed class BalanceIncludedReportId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private BalanceIncludedReportId() { }
#pragma warning restore CS8618

    private BalanceIncludedReportId(Guid value)
    {
        Value = value;
    }

    public static BalanceIncludedReportId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static BalanceIncludedReportId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}