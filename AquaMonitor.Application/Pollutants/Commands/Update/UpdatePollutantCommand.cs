using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Pollutants.Commands.Update;

public record UpdatePollutantCommand(
    Guid Id,
    string Name,
    string Description
) : IRequest<ErrorOr<Success>>;