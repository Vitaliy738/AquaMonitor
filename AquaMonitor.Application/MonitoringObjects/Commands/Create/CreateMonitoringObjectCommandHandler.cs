using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Application.MonitoringObjects.Commands.Update;
using AquaMonitor.Contracts.MonitoringObjects;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Create;

public class CreateMonitoringObjectCommandHandler : IRequestHandler<CreateMonitoringObjectCommand, ErrorOr<MonitoringObjectIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateMonitoringObjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<MonitoringObjectIdResponse>> Handle(CreateMonitoringObjectCommand request, CancellationToken cancellationToken)
    {
        var riverBasinId = RiverBasinId.Create(request.RiverBasinId);

        bool riverBasinExists = await _context.RiverBasins
            .AnyAsync(r => r.Id == riverBasinId, cancellationToken);

        if (!riverBasinExists)
        {
            return Error.NotFound(
                code: "RiverBasin.NotFound",
                description: "Specified River Basin does not exist.");
        }

        bool stationCodeExists = await _context.MonitoringObjects
            .AnyAsync(m => m.StationCode == request.StationCode, cancellationToken);

        if (stationCodeExists)
        {
            return Error.Conflict(
                code: "MonitoringObject.DuplicateStationCode",
                description: "Monitoring object with the specified station code already exists.");
        }
        
        var katottgResult = KatottgCode.Create(request.KatottgCode);
        if (katottgResult.IsError)
        {
            return katottgResult.Errors;
        }

        var katottg = katottgResult.Value;

        var geoLocationResult = GeoLocation.Create(request.Latitude, request.Longitude);
        if (geoLocationResult.IsError)
        {
            return geoLocationResult.Errors;
        }

        var geoLocation = geoLocationResult.Value;
        
        var surfaceAreaResult = SurfaceArea.FromSquareKilometers(request.SurfaceAreaKm2);
        if (surfaceAreaResult.IsError)
        {
            return surfaceAreaResult.Errors;
        }

        var surfaceArea = surfaceAreaResult.Value;

        var monitoringObjectResult = MonitoringObject.Create(
            request.Name,
            request.Description,
            request.StationCode,
            katottg,
            request.WaterObjectType,
            request.IsHeavilyModifiedOrArtificial,
            riverBasinId,
            geoLocation,
            surfaceArea
        );

        if (monitoringObjectResult.IsError)
        {
            return monitoringObjectResult.Errors;
        }

        var monitoringObject = monitoringObjectResult.Value;

        await _context.MonitoringObjects.AddAsync(monitoringObject, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new MonitoringObjectIdResponse(monitoringObject.Id.Value);
    }
}