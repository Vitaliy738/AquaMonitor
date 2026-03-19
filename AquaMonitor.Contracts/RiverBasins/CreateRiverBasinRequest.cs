namespace AquaMonitor.Contracts.RiverBasins;

public record CreateRiverBasinRequest
(
    string Code,
    string Name,
    string Description
);