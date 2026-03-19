using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Delete;

public record DeleteMonitoringObjectCommand(Guid Id) : IRequest<ErrorOr<Unit>>;