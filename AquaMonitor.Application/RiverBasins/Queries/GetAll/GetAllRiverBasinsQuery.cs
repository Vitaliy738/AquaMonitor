using AquaMonitor.Contracts.RiverBasins;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.RiverBasins.Queries.GetAll;

public record GetAllRiverBasinsQuery() : IRequest<ErrorOr<IReadOnlyList<RiverBasinResponse>>>;