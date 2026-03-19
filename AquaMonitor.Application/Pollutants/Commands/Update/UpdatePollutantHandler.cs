using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.Pollutants.Commands.Update;

public class UpdatePollutantHandler : IRequestHandler<UpdatePollutantCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public UpdatePollutantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(UpdatePollutantCommand request, CancellationToken cancellationToken)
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

        bool nameExists = await _context.Pollutants
            .AnyAsync(p => p.Name == request.Name && p.Id != pollutantId, cancellationToken);

        if (nameExists)
        {
            return Error.Conflict(
                code: "Pollutant.DuplicateName",
                description: "Pollutant with the specified name already exists.");
        }

        var updateResult = pollutant.Update(
            request.Name,
            request.Description
        );

        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}