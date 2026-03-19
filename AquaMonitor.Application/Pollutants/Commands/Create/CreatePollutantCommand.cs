using AquaMonitor.Contracts.Pollutants;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Pollutants.Commands.Create;

public record CreatePollutantCommand(
    string StateCode,
    string Name,
    string? Description,
    string CasNumber,
    string? EuNumber,
    bool IsPriorityHazardous
) : IRequest<ErrorOr<PollutantIdResponse>>;