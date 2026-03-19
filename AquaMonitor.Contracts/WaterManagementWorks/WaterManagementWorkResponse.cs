namespace AquaMonitor.Contracts.WaterManagementWorks;

public record WaterManagementWorkResponse(
    Guid Id,
    string Code,
    string Name,
    string Description,
    string FlowDirection,
    string SourceType
);