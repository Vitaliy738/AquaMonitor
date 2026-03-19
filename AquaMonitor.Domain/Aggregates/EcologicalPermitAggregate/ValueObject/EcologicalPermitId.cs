namespace AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;

public sealed class EcologicalPermitId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private EcologicalPermitId() { }
#pragma warning restore CS8618

    private EcologicalPermitId(Guid value)
    {
        Value = value;
    }

    public static EcologicalPermitId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static EcologicalPermitId Create(Guid value)
    {
        return new(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}