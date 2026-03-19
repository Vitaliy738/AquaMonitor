using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Delete;

public class DeleteEnvironmentalStandardHandler
    : IRequestHandler<DeleteEnvironmentalStandardCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public DeleteEnvironmentalStandardHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteEnvironmentalStandardCommand request, CancellationToken cancellationToken)
    {
        var standardId = EnvironmentalQualityStandardId.Create(request.Id);

        var standard = await _context.EnvironmentalQualityStandards
            .FirstOrDefaultAsync(s => s.Id == standardId, cancellationToken);

        if (standard is null)
        {
            return Error.NotFound(
                code: "EnvironmentalStandard.NotFound",
                description: "Environmental standard not found.");
        }

        standard.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}