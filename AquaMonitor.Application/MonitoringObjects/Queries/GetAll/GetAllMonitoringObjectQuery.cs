using AquaMonitor.Contracts.MonitoringObjects;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringObjects.Queries.GetAll;

public record GetAllMonitoringObjectQuery() : IRequest<ErrorOr<IReadOnlyList<MonitoringObjectResponse>>>;