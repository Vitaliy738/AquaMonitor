using AquaMonitor.Contracts.MonitoringSubjects;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Create;

public record CreateMonitoringSubjectCommand(
    string Name,
    string EdrpouCode,
    string KatottgCode,
    Guid IndustryBranchId,
    string Address,
    string ContactEmail
) : IRequest<ErrorOr<MonitoringSubjectIdResponse>>;