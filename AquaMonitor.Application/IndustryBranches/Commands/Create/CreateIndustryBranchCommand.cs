using AquaMonitor.Contracts.IndustryBranches;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.IndustryBranches.Create;

public record CreateIndustryBranchCommand(
    string Code, 
    string Name, 
    string Description
) : IRequest<ErrorOr<IndustryBranchIdResponse>>;