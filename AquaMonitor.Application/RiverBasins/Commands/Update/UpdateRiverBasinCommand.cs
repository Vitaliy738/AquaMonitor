using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.RiverBasins.Commands.Update;

public record UpdateRiverBasinCommand (
    Guid Id,
    string Name,
    string Description
) : IRequest<ErrorOr<Success>>;