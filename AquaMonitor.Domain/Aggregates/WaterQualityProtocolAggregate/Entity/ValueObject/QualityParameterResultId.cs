namespace AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity.ValueObject;

public sealed class QualityParameterResultId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private QualityParameterResultId() { }
#pragma warning restore CS8618

    private QualityParameterResultId(Guid value)
    {
        Value = value;
    }

    public static QualityParameterResultId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public static QualityParameterResultId Create(Guid value)
    {
        return new(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}