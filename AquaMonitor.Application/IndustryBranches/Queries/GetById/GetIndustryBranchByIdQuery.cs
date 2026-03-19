using AquaMonitor.Contracts.IndustryBranches;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.IndustryBranches.Queries.GetById;

public record GetIndustryBranchByIdQuery(Guid Id) : IRequest<ErrorOr<IndustryBranchResponse>>;