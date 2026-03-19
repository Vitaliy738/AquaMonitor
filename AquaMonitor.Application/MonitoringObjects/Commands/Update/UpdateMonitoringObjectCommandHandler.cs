using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Update;

public class UpdateMonitoringObjectCommandHandler : IRequestHandler<UpdateMonitoringObjectCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public UpdateMonitoringObjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(UpdateMonitoringObjectCommand request, CancellationToken cancellationToken)
    {
        var monitoringObjectId = MonitoringObjectId.Create(request.Id);

        var monitoringObject = await _context.MonitoringObjects
            .FirstOrDefaultAsync(m => m.Id == monitoringObjectId, cancellationToken);

        if (monitoringObject is null)
        {
            return Error.NotFound(
                code: "MonitoringObject.NotFound",
                description: "Monitoring object not found.");
        }

        var surfaceAreaResult = SurfaceArea.FromSquareKilometers(request.SurfaceAreaKm2);
        if (surfaceAreaResult.IsError)
        {
            return surfaceAreaResult.Errors;
        }

        var surfaceArea = surfaceAreaResult.Value;

        var updateResult = monitoringObject.Update(
            request.Name,
            request.Description,
            request.IsHeavilyModifiedOrArtificial,
            surfaceArea
        );

        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}