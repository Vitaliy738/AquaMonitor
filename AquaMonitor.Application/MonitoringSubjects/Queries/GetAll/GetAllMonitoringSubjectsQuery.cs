using AquaMonitor.Contracts.MonitoringSubjects;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringSubjects.Queries.GetAll;

public record GetAllMonitoringSubjectsQuery() : IRequest<ErrorOr<IReadOnlyList<MonitoringSubjectResponse>>>;