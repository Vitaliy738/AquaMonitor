using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Delete;

public record DeleteEnvironmentalStandardCommand(Guid Id) : IRequest<ErrorOr<Unit>>;