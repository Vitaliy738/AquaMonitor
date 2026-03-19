using AquaMonitor.Contracts.Pollutants;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Pollutants.Queries.GetAll;

public record GetAllPollutantQuery() : IRequest<ErrorOr<IReadOnlyList<PollutantResponse>>>;