using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;

public class EnvironmentalQualityStandard : AggregateRoot<EnvironmentalQualityStandardId>
{
    public PollutantId PollutantId { get; private set; }
    
    public WaterMacroCategory WaterMacroCategory { get; private set; }

    public DateTime ValidFrom { get; private set; }
    public DateTime? ValidTo { get; private set; }

    public RegulatoryDocumentReference RegulatoryDocument { get; private set; }

    public Concentration? PnecLimit { get; private set; }
    
    public Concentration? AnnualAverageLimit { get; private set; }
    
    public Concentration? MaxAllowableConcentration { get; private set; }
    
    public Concentration? BiotaLimit { get; private set; }
    
#pragma warning disable CS8618
    private EnvironmentalQualityStandard() : base() { }
#pragma warning restore CS8618

    private EnvironmentalQualityStandard(
        EnvironmentalQualityStandardId id,
        PollutantId pollutantId,
        WaterMacroCategory waterMacroCategory,
        DateTime validFrom,
        DateTime? validTo,
        RegulatoryDocumentReference regulatoryDocument,
        Concentration? pnecLimit,
        Concentration? annualAverageLimit,
        Concentration? maxAllowableConcentration,
        Concentration? biotaLimit)
        : base(id)
    {
        PollutantId = pollutantId;
        WaterMacroCategory = waterMacroCategory;
        ValidFrom = validFrom;
        ValidTo = validTo;
        RegulatoryDocument = regulatoryDocument;
        PnecLimit = pnecLimit;
        AnnualAverageLimit = annualAverageLimit;
        MaxAllowableConcentration = maxAllowableConcentration;
        BiotaLimit = biotaLimit;
    }

    public static ErrorOr<EnvironmentalQualityStandard> Create(
        PollutantId pollutantId,
        WaterMacroCategory waterMacroCategory,
        DateTime validFrom,
        DateTime? validTo,
        RegulatoryDocumentReference regulatoryDocument,
        Concentration? pnecLimit,
        Concentration? annualAverageLimit,
        Concentration? maxAllowableConcentration,
        Concentration? biotaLimit)
    {
        if (validTo.HasValue && validTo.Value < validFrom)
            return Errors.EnvironmentalQualityStandard.InvalidDateRange;

        if (pnecLimit is null && annualAverageLimit is null && maxAllowableConcentration is null && biotaLimit is null)
            return Errors.EnvironmentalQualityStandard.NoLimitsProvided;

        return new EnvironmentalQualityStandard(
            EnvironmentalQualityStandardId.CreateUnique(),
            pollutantId,
            waterMacroCategory,
            validFrom, 
            validTo, 
            regulatoryDocument, 
            pnecLimit,
            annualAverageLimit, 
            maxAllowableConcentration,
            biotaLimit
        );
    }
    
    public ErrorOr<Success> Deprecate(DateTime validTo)
    {
        if (validTo < ValidFrom) 
            return Errors.EnvironmentalQualityStandard.InvalidDeprecationDate;
            
        ValidTo = validTo;
        return Result.Success;
    }
}