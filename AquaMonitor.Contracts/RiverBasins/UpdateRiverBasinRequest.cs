namespace AquaMonitor.Contracts.RiverBasins;

public record UpdateRiverBasinRequest (
    string Name,
    string Description
);