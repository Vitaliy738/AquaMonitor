using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Delete;

public class DeleteWaterManagementWorkHandler
    : IRequestHandler<DeleteWaterManagementWorkCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public DeleteWaterManagementWorkHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteWaterManagementWorkCommand request, CancellationToken cancellationToken)
    {
        var workId = WaterManagementWorkId.Create(request.Id);

        var work = await _context.WaterManagementWorks
            .FirstOrDefaultAsync(w => w.Id == workId, cancellationToken);

        if (work is null)
        {
            return Error.NotFound(
                code: "WaterManagementWork.NotFound",
                description: "Water management work not found.");
        }

        work.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}