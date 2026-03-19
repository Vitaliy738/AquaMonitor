using AquaMonitor.Contracts.RiverBasins;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.RiverBasins.Queries.GetById;

public record GetRiverBasinsByIdQuery(Guid Id) : IRequest<ErrorOr<RiverBasinResponse>>;