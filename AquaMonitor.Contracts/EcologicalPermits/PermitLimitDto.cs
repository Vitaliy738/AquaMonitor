namespace AquaMonitor.Contracts.EcologicalPermits;

public record PermitLimitDto(
    Guid WaterManagementWorkId,
    double VolumeLimit,
    Guid MonitoringObjectId
);