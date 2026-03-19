using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.RiverBasins.Commands.Delete;

public class DeleteRiverBasinCommandHandler : IRequestHandler<DeleteRiverBasinCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public DeleteRiverBasinCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(DeleteRiverBasinCommand request, CancellationToken cancellationToken)
    {
        var riverBasinId = RiverBasinId.Create(request.Id);

        var riverBasin = await _context.RiverBasins
            .FirstOrDefaultAsync(r => r.Id == riverBasinId, cancellationToken);

        if (riverBasin is null)
        {
            return Error.NotFound(
                code: "RiverBasin.NotFound",
                description: "River basin not found.");
        }

        riverBasin.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}