using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.IndustryBranches.Update;

public record UpdateIndustryBranchCommand(
    Guid Id,
    string Name, 
    string Description
) : IRequest<ErrorOr<Unit>>;