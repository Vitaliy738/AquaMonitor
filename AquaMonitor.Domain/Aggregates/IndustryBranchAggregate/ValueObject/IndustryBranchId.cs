namespace AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;

public sealed class IndustryBranchId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private IndustryBranchId() { }
#pragma warning restore CS8618

    private IndustryBranchId(Guid value)
    {
        Value = value;
    }

    public static IndustryBranchId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static IndustryBranchId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}