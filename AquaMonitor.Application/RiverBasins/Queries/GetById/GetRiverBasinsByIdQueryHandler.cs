using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.RiverBasins;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.RiverBasins.Queries.GetById;

public class GetRiverBasinsByIdQueryHandler : IRequestHandler<GetRiverBasinsByIdQuery, ErrorOr<RiverBasinResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetRiverBasinsByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<RiverBasinResponse>> Handle(GetRiverBasinsByIdQuery request, CancellationToken cancellationToken)
    {
        var riverBasinId = RiverBasinId.Create(request.Id);

        var response = await _context.RiverBasins
            .AsNoTracking()
            .Where(r => r.Id == riverBasinId)
            .Select(r => new RiverBasinResponse(
                r.Id.Value,
                r.Code,
                r.Name,
                r.Description))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
        {
            return Error.NotFound(
                code: "RiverBasin.NotFound",
                description: "River basin not found.");
        }

        return response;
    }
}