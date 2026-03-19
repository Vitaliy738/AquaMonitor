using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.RiverBasins.Commands.Delete;

public record DeleteRiverBasinCommand(Guid Id) : IRequest<ErrorOr<Success>>;