using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Application.RiverBasins.Queries.GetById;
using AquaMonitor.Contracts.RiverBasins;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.RiverBasins.Queries.GetAll;

public class GetAllRiverBasinsQueryHandler  : IRequestHandler<GetAllRiverBasinsQuery, ErrorOr<IReadOnlyList<RiverBasinResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllRiverBasinsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<IReadOnlyList<RiverBasinResponse>>> Handle(GetAllRiverBasinsQuery request, CancellationToken cancellationToken)
    {
        var response = await _context.RiverBasins
            .AsNoTracking()
            .Where(r => r.IsActive == true)
            .Select(r => new RiverBasinResponse(
                r.Id.Value,
                r.Code,
                r.Name,
                r.Description))
            .ToListAsync(cancellationToken);

        return response;
    }
}