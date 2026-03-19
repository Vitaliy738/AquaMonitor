using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.Pollutants;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.Pollutants.Queries.GetAll;

public class GetAllPollutantQueryHandler
    : IRequestHandler<GetAllPollutantQuery, ErrorOr<IReadOnlyList<PollutantResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllPollutantQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<IReadOnlyList<PollutantResponse>>> Handle(GetAllPollutantQuery request,
        CancellationToken cancellationToken)
    {
        var response = await _context.Pollutants
            .AsNoTracking()
            .Select(p => new PollutantResponse(
                p.Id.Value,
                p.StateCode.Value,
                p.Name,
                p.Description,
                p.CasNumber.Value,
                p.EuNumber.Value,
                p.IsPriorityHazardous))
            .ToListAsync(cancellationToken);

        return response;
    }
}