using AquaMonitor.Contracts.EcologicalPermits;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetMy;

public record GetMyEcologicalPermitHeadersQuery(Guid SubjectId) : IRequest<ErrorOr<IReadOnlyList<EcologicalPermitHeaderResponse>>>;