namespace AquaMonitor.Contracts.EnvironmentalStandards;

public record EnvironmentalStandardResponse(
    Guid Id,
    Guid PollutantId,
    string PollutantName,
    string WaterObjectType,
    DateTime ValidFrom,
    DateTime? ValidTo,
    string RegulatoryDocument,
    double? PnecLimit,
    double? AnnualAverageLimit,
    double? MaxAllowableConcentration,
    double? BiotaLimit
);