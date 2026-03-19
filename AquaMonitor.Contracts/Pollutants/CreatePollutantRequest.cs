namespace AquaMonitor.Contracts.Pollutants;

public record CreatePollutantRequest(
    string StateCode,
    string Name,
    string Description,
    string CasNumber,
    string EuNumber,
    bool IsPriorityHazardous
);