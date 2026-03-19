using AquaMonitor.Contracts.EcologicalPermits;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Create;

public record CreateEcologicalPermitCommand(
    string PermitNumber,
    Guid MonitoringSubjectId,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    List<CreatePermitLimitCommand> Limits
) : IRequest<ErrorOr<EcologicalPermitIdResponse>>;