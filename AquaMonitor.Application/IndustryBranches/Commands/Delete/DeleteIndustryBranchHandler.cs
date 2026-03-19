using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Application.IndustryBranches.Delete;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.IndustryBranches.Commands.Delete;

public class DeleteIndustryBranchHandler
    : IRequestHandler<DeleteIndustryBranchCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public DeleteIndustryBranchHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteIndustryBranchCommand request, CancellationToken cancellationToken)
    {
        var industryBranchId = IndustryBranchId.Create(request.Id);

        var industryBranch = await _context.IndustryBranches
            .FirstOrDefaultAsync(i => i.Id == industryBranchId, cancellationToken);

        if (industryBranch is null)
        {
            return Error.NotFound(
                code: "IndustryBranch.NotFound",
                description: "Industry branch not found.");
        }

        industryBranch.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}