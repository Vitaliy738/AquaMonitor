using AquaMonitor.Contracts.RiverBasins;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.RiverBasins.Commands.Create;

public record CreateRiverBasinCommand
(
    string Code,
    string Name,
    string Description
) : IRequest<ErrorOr<RiverBasinIdResponse>>;