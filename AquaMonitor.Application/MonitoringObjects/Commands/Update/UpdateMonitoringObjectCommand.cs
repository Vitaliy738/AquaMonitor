using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Update;

public record UpdateMonitoringObjectCommand(
    Guid Id,
    string Name,
    string Description,
    bool IsHeavilyModifiedOrArtificial,
    double SurfaceAreaKm2
) : IRequest<ErrorOr<Success>>;