using AquaMonitor.Contracts.EcologicalPermits;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetById;

public record GetEcologicalPermitByIdQuery(Guid? SubjectId, Guid Id) : IRequest<ErrorOr<EcologicalPermitResponse>>;