using AquaMonitor.Contracts.MonitoringSubjects;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringSubjects.Queries.GetMy;

public record GetMyMonitoringSubjectsQuery(Guid UserId) : IRequest<ErrorOr<IReadOnlyList<MonitoringSubjectResponse>>>;