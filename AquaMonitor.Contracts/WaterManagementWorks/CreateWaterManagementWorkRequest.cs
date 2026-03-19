namespace AquaMonitor.Contracts.WaterManagementWorks;

public record CreateWaterManagementWorkRequest(
    string Code,
    string Name,
    string Description,
    string FlowDirection,
    string SourceType
);