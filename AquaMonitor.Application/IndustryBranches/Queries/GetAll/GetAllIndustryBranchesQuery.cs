using AquaMonitor.Contracts.IndustryBranches;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.IndustryBranches.Queries.GetAll;

public record GetAllIndustryBranchesQuery() : IRequest<ErrorOr<IReadOnlyList<IndustryBranchResponse>>>;