namespace AquaMonitor.Contracts.WaterManagementWorks;

public record UpdateWaterManagementWorkRequest(
    Guid Id,
    string Name,
    string Description
);