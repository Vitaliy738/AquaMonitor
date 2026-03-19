using AquaMonitor.Contracts.EcologicalPermits;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetAllHeaders;

public record GetAllEcologicalPermitHeadersQuery() : IRequest<ErrorOr<IReadOnlyList<EcologicalPermitHeaderResponse>>>;