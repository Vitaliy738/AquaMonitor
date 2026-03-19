using AquaMonitor.Contracts.Pollutants;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Pollutants.Queries.GetById;

public record GetPollutantByIdQuery(Guid Id) : IRequest<ErrorOr<PollutantResponse>>;