namespace AquaMonitor.Contracts.Pollutants;

public record PollutantResponse(
    Guid Id,
    string StateCode,
    string Name,
    string? Description,
    string CasNumber,
    string? EuNumber,
    bool IsPriorityHazardous
);