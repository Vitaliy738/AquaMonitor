using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Application.IndustryBranches.Create;
using AquaMonitor.Contracts.IndustryBranches;
using AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.IndustryBranches.Commands.Create;

public class CreateIndustryBranchHandler 
    : IRequestHandler<CreateIndustryBranchCommand, ErrorOr<IndustryBranchIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateIndustryBranchHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IndustryBranchIdResponse>> Handle(CreateIndustryBranchCommand request, CancellationToken cancellationToken)
    {
        bool exists = await _context.IndustryBranches
            .AnyAsync(i => i.Name == request.Name, cancellationToken);

        if (exists)
        {
            return Error.Conflict(
                code: "IndustryBranch.DuplicateName",
                description: "Industry branch with the specified name already exists.");
        }

        var industryBranchResult = IndustryBranch.Create(request.Code, request.Name, request.Description);

        if (industryBranchResult.IsError)
        {
            return industryBranchResult.Errors;
        }

        var industryBranch = industryBranchResult.Value;

        await _context.IndustryBranches.AddAsync(industryBranch, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new IndustryBranchIdResponse(industryBranch.Id.Value);
    }
}