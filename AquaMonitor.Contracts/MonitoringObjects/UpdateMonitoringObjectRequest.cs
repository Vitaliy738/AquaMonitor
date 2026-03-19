namespace AquaMonitor.Contracts.MonitoringObjects;

public record UpdateMonitoringObjectRequest
(
    string Name,
    string Description,
    bool IsHeavilyModifiedOrArtificial,
    double SurfaceAreaKm2
);