namespace AquaMonitor.Contracts.MonitoringObjects;

public record CreateMonitoringObjectRequest
(
    string Name,
    string Description,
    string StationCode,
    string KatottgCode,
    string WaterObjectType,
    bool IsHeavilyModifiedOrArtificial,
    Guid RiverBasinId,
    double Latitude,
    double Longitude,
    double SurfaceAreaKm2
);