using AquaMonitor.Contracts.MonitoringObjects;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringObjects.Queries.GetById;

public record GetMonitoringObjectByIdQuery(Guid Id) : IRequest<ErrorOr<MonitoringObjectResponse>>;