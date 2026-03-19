using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.MonitoringObjects;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringObjects.Queries.GetById;

public class GetMonitoringObjectByIdQueryHandler 
    : IRequestHandler<GetMonitoringObjectByIdQuery, ErrorOr<MonitoringObjectResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetMonitoringObjectByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<MonitoringObjectResponse>> Handle(GetMonitoringObjectByIdQuery request, CancellationToken cancellationToken)
    {
        var monitoringObjectId = MonitoringObjectId.Create(request.Id);

        var queryResult = await _context.MonitoringObjects
            .AsNoTracking()
            .Where(m => m.Id == monitoringObjectId)
            .Join(
                _context.RiverBasins.AsNoTracking(),
                m => m.RiverBasinId,
                rb => rb.Id,
                (m, rb) => new 
                {
                    Id = m.Id.Value,
                    m.Name,
                    m.Description,
                    m.StationCode,
                    KatottgCode = m.KatottgCode.Value,
                    m.WaterObjectType,
                    m.IsHeavilyModifiedOrArtificial,
                    RiverBasinId = rb.Id.Value,
                    RiverBasinName = rb.Name,
                    m.Location.Latitude,
                    m.Location.Longitude,
                    m.SurfaceArea.ValueSquareKm
                }
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (queryResult is null)
        {
            return Error.NotFound(
                code: "MonitoringObject.NotFound",
                description: "Monitoring object not found.");
        }

        return new MonitoringObjectResponse(
            queryResult.Id,
            queryResult.Name,
            queryResult.Description,
            queryResult.StationCode,
            queryResult.KatottgCode,
            queryResult.WaterObjectType.ToString(),
            queryResult.IsHeavilyModifiedOrArtificial,
            queryResult.RiverBasinId,
            queryResult.RiverBasinName,
            queryResult.Latitude,
            queryResult.Longitude,
            queryResult.ValueSquareKm
        );
    }
}