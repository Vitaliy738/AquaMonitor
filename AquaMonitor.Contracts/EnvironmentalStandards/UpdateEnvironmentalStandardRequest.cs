namespace AquaMonitor.Contracts.EnvironmentalStandards;

public record UpdateEnvironmentalStandardRequest(
    DateTime ValidFrom,
    DateTime? ValidTo,
    string RegulatoryDocument,
    double AnnualAverageLimit,
    double MaxAllowableConcentration
);