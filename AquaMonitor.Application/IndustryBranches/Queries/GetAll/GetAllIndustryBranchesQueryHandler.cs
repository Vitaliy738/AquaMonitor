using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.IndustryBranches;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.IndustryBranches.Queries.GetAll;

public class GetAllIndustryBranchesQueryHandler
    : IRequestHandler<GetAllIndustryBranchesQuery, ErrorOr<IReadOnlyList<IndustryBranchResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllIndustryBranchesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<IReadOnlyList<IndustryBranchResponse>>> Handle(GetAllIndustryBranchesQuery request, CancellationToken cancellationToken)
    {
        var response = await _context.IndustryBranches
            .AsNoTracking()
            .Select(i => new IndustryBranchResponse(
                i.Id.Value,
                i.Code,
                i.Name,
                i.Description))
            .ToListAsync(cancellationToken);

        return response;
    }
}