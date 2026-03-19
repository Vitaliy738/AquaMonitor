namespace AquaMonitor.Contracts.EcologicalPermits;

public record PermitLimitResponse(
    Guid Id,
    Guid WaterManagementWorkId,
    string WaterManagementWorkName,
    double VolumeLimit,
    Guid MonitoringObjectId,
    string MonitoringObjectName
);