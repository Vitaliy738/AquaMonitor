using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Pollutants.Commands.Delete;

public record DeletePollutantCommand(Guid Id) : IRequest<ErrorOr<Unit>>;