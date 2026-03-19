using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;

namespace AquaMonitor.Contracts.MonitoringObjects;

public record MonitoringObjectResponse(
    Guid Id,
    string Name,
    string Description,
    string StationCode,
    string KatottgCode,
    string WaterObjectType,
    bool IsHeavilyModifiedOrArtificial,
    Guid RiverBasinId,
    string RiverBasinName,
    double Latitude,
    double Longitude,
    double ValueSquareKm
);