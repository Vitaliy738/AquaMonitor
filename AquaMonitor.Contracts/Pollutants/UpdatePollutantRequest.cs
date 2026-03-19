namespace AquaMonitor.Contracts.Pollutants;

public record UpdatePollutantRequest(
    string Name,
    string Description
);