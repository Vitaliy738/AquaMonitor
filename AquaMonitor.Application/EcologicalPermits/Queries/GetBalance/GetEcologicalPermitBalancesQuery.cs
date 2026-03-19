using AquaMonitor.Contracts.EcologicalPermits.CalculateBalance;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetBalance;

public record GetEcologicalPermitBalancesQuery(Guid? ActiveSubjectId, Guid? PermitId, int CalculationYear) : IRequest<ErrorOr<IReadOnlyList<PermitBalanceResponse>>>;