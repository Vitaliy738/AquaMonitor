using AquaMonitor.Contracts.MonitoringObjects;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Create;

public record CreateMonitoringObjectCommand(
    string Name,
    string Description,
    string StationCode,
    string KatottgCode,
    WaterObjectType WaterObjectType,
    bool IsHeavilyModifiedOrArtificial,
    Guid RiverBasinId,
    double Latitude,
    double Longitude,
    double SurfaceAreaKm2
) : IRequest<ErrorOr<MonitoringObjectIdResponse>>;