namespace AquaMonitor.Contracts.EnvironmentalStandards;

public record CreateEnvironmentalStandardRequest(
    Guid PollutantId,
    string WaterObjectType,
    DateTime ValidFrom,
    DateTime? ValidTo,
    string RegulatoryDocument,
    double AnnualAverageLimit,
    double MaxAllowableConcentration
);