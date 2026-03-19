using AquaMonitor.Contracts.EnvironmentalStandards;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EnvironmentalStandards.Queries.GetAll;

public record GetAllEnvironmentalStandardQuery() : IRequest<ErrorOr<IReadOnlyList<EnvironmentalStandardResponse>>>;