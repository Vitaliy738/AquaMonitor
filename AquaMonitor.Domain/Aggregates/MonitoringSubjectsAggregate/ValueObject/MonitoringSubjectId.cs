namespace AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;

public sealed class MonitoringSubjectId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private MonitoringSubjectId() { }
#pragma warning restore CS8618

    private MonitoringSubjectId(Guid value)
    {
        Value = value;
    }

    public static MonitoringSubjectId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static MonitoringSubjectId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}