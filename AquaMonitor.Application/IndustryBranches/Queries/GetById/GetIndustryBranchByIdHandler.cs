using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.IndustryBranches;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.IndustryBranches.Queries.GetById;

public class GetIndustryBranchByIdHandler
    : IRequestHandler<GetIndustryBranchByIdQuery, ErrorOr<IndustryBranchResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetIndustryBranchByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IndustryBranchResponse>> Handle(GetIndustryBranchByIdQuery request, CancellationToken cancellationToken)
    {
        var industryBranchId = IndustryBranchId.Create(request.Id);

        var response = await _context.IndustryBranches
            .AsNoTracking()
            .Where(i => i.Id == industryBranchId)
            .Select(i => new IndustryBranchResponse(
                i.Id.Value,
                i.Code,
                i.Name,
                i.Description))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
        {
            return Error.NotFound(
                code: "IndustryBranch.NotFound",
                description: "Industry branch not found.");
        }

        return response;
    }
}