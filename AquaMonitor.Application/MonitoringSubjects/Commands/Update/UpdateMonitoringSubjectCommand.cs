using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Update;

public record UpdateMonitoringSubjectCommand(
    Guid Id,
    string Name,
    string KatottgCode,
    Guid IndustryBranchId,
    string Address,
    string ContactEmail
) : IRequest<ErrorOr<Success>>;