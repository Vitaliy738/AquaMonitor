using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Delete;

public class DeleteEcologicalPermitHandler
    : IRequestHandler<DeleteEcologicalPermitCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public DeleteEcologicalPermitHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteEcologicalPermitCommand request, CancellationToken cancellationToken)
    {
        var permitId = EcologicalPermitId.Create(request.Id);

        var permit = await _context.EcologicalPermits
            .FirstOrDefaultAsync(p => p.Id == permitId, cancellationToken);

        if (permit is null)
        {
            return Error.NotFound(
                code: "EcologicalPermit.NotFound",
                description: "Ecological permit not found.");
        }

        permit.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}