namespace AquaMonitor.Domain.DictionaryEntity.Reports.ValueObject;

public sealed class WaterQualityProtocolId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private WaterQualityProtocolId() { }
#pragma warning restore CS8618
    
    private WaterQualityProtocolId(Guid value) => Value = value;
    public static WaterQualityProtocolId CreateUnique() => new(Guid.NewGuid());
    public static WaterQualityProtocolId Create(Guid value) => new(value);
    public override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}