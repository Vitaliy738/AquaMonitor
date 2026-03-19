using AquaMonitor.Contracts.MonitoringObjects;
using AquaMonitor.Contracts.MonitoringSubjects;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringSubjects.Queries.GetById;

public record GetMonitoringSubjectByIdQuery(Guid Id) : IRequest<ErrorOr<MonitoringSubjectResponse>>;