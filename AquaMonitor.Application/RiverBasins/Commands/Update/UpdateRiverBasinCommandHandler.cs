using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.RiverBasins.Commands.Update;

public class UpdateRiverBasinCommandHandler : IRequestHandler<UpdateRiverBasinCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public UpdateRiverBasinCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(UpdateRiverBasinCommand request, CancellationToken cancellationToken)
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

        bool nameExists = await _context.RiverBasins
            .AnyAsync(r => r.Name == request.Name && r.Id != riverBasinId, cancellationToken);

        if (nameExists)
        {
            return Error.Conflict(
                code: "RiverBasin.DuplicateName",
                description: "River basin with the specified name already exists.");
        }

        var updateResult = riverBasin.Update(request.Name, request.Description);

        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}