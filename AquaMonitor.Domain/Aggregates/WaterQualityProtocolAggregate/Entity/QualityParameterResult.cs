using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity.ValueObject;
using AquaMonitor.Domain.DictionaryEntity.Reports.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity;

public class QualityParameterResult : Entity<QualityParameterResultId>
{
    public WaterQualityProtocolId WaterQualityProtocolId { get; private set; }
    public PollutantId PollutantId { get; private set; }

    public Concentration Value { get; private set; }
    public string MethodologyCode { get; private set; }
    public bool IsBelowLimitOfQuantification { get; private set; }

#pragma warning disable CS8618
    private QualityParameterResult() : base()
    {
        
    }
#pragma warning restore CS8618

    internal QualityParameterResult(
        WaterQualityProtocolId protocolId,
        PollutantId pollutantId,
        Concentration value,
        string methodologyCode,
        bool isBelowLoQ) : base(QualityParameterResultId.CreateUnique())
    {
        WaterQualityProtocolId = protocolId;
        PollutantId = pollutantId;
        Value = value;
        MethodologyCode = methodologyCode;
        IsBelowLimitOfQuantification = isBelowLoQ;
    }

    internal void Update(Concentration newValue, string newMethodology, bool isBelowLoQ)
    {
        Value = newValue;
        MethodologyCode = newMethodology;
        IsBelowLimitOfQuantification = isBelowLoQ;
    }
}