namespace AquaMonitor.Contracts.RiverBasins;

public record RiverBasinResponse
(
    Guid Id,
    string Code,
    string Name,
    string Description
);