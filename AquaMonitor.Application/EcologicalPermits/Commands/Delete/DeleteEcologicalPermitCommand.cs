using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Delete;

public record DeleteEcologicalPermitCommand(Guid Id) : IRequest<ErrorOr<Unit>>;