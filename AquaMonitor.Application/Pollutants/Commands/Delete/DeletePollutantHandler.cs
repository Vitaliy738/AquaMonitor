using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.Pollutants.Commands.Delete;

public class DeletePollutantHandler
    : IRequestHandler<DeletePollutantCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public DeletePollutantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(DeletePollutantCommand request, CancellationToken cancellationToken)
    {
        var pollutantId = PollutantId.Create(request.Id);

        var pollutant = await _context.Pollutants
            .FirstOrDefaultAsync(p => p.Id == pollutantId, cancellationToken);

        if (pollutant is null)
        {
            return Error.NotFound(
                code: "Pollutant.NotFound",
                description: "Pollutant not found.");
        }

        pollutant.Deactivate();
        
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}