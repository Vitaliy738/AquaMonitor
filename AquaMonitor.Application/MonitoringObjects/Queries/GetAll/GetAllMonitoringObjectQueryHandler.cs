using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.MonitoringObjects;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringObjects.Queries.GetAll;

public class GetAllMonitoringObjectQueryHandler 
    : IRequestHandler<GetAllMonitoringObjectQuery, ErrorOr<IReadOnlyList<MonitoringObjectResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllMonitoringObjectQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<MonitoringObjectResponse>>> Handle(GetAllMonitoringObjectQuery request, CancellationToken cancellationToken)
    {
        var queryResult = await _context.MonitoringObjects
            .AsNoTracking()
            .Join(
                _context.RiverBasins.AsNoTracking(),
                m => m.RiverBasinId,
                rb => rb.Id,
                (m, rb) => new 
                {
                    Id = m.Id.Value,
                    Name = m.Name,
                    Description = m.Description,
                    StationCode = m.StationCode,
                    KatottgCode = m.KatottgCode.Value,
                    WaterObjectType = m.WaterObjectType,
                    IsHeavilyModifiedOrArtificial = m.IsHeavilyModifiedOrArtificial,
                    RiverBasinId = rb.Id.Value,
                    RiverBasinName = rb.Name,
                    Latitude = m.Location.Latitude,
                    Longitude = m.Location.Longitude,
                    ValueSquareKm = m.SurfaceArea.ValueSquareKm
                }
            )
            .ToListAsync(cancellationToken);

        var response = queryResult.Select(result => new MonitoringObjectResponse(
            result.Id,
            result.Name,
            result.Description,
            result.StationCode,
            result.KatottgCode,
            result.WaterObjectType.ToString(),
            result.IsHeavilyModifiedOrArtificial,
            result.RiverBasinId,
            result.RiverBasinName,
            result.Latitude,
            result.Longitude,
            result.ValueSquareKm
        )).ToList();

        return response;
    }
}