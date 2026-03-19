using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;

namespace AquaMonitor.Contracts.EnvironmentalStandards;

public record EnvironmentalStandardResult(
    EnvironmentalQualityStandard EnvironmentalQualityStandard,
    Pollutant Pollutant
);