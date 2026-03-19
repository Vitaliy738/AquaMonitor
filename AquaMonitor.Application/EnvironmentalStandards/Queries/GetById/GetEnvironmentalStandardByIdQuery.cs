using AquaMonitor.Contracts.EnvironmentalStandards;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EnvironmentalStandards.Queries.GetById;

public record GetEnvironmentalStandardByIdQuery(Guid Id) : IRequest<ErrorOr<EnvironmentalStandardResponse>>;