using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Delete;

public record DeleteMonitoringSubjectCommand(Guid Id) : IRequest<ErrorOr<Success>>;