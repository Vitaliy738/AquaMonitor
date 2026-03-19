namespace AquaMonitor.Application.EcologicalPermits.Commands.Create;

public record CreatePermitLimitCommand(
    Guid WaterManagementWorkId,
    double VolumeLimit,
    Guid MonitoringObjectId
);