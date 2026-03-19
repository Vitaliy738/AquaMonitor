using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Delete;

public class DeleteMonitoringObjectCommandHandler 
    : IRequestHandler<DeleteMonitoringObjectCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public DeleteMonitoringObjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteMonitoringObjectCommand request, CancellationToken cancellationToken)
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

        monitoringObject.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}