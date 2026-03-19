using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.IndustryBranches.Delete;

public record DeleteIndustryBranchCommand(Guid Id) : IRequest<ErrorOr<Unit>>;