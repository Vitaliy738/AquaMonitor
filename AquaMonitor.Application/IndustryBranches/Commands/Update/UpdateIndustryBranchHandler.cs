using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Application.IndustryBranches.Update;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.IndustryBranches.Commands.Update;

public class UpdateIndustryBranchHandler
    : IRequestHandler<UpdateIndustryBranchCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public UpdateIndustryBranchHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateIndustryBranchCommand request, CancellationToken cancellationToken)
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

        bool nameExists = await _context.IndustryBranches
            .AnyAsync(i => i.Name == request.Name && i.Id != industryBranchId, cancellationToken);

        if (nameExists)
        {
            return Error.Conflict(
                code: "IndustryBranch.DuplicateName",
                description: "Industry branch with the specified name already exists.");
        }

        industryBranch.Update(request.Name, request.Description);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}