using AquaMonitor.Application.EcologicalPermits.Commands.Create;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Update;

public record UpdateEcologicalPermitCommand(
    Guid Id,
    string PermitNumber,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    List<CreatePermitLimitCommand> Limits
) : IRequest<ErrorOr<Unit>>;