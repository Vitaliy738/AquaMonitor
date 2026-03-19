using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Update;

public class UpdateEnvironmentalStandardHandler
    : IRequestHandler<UpdateEnvironmentalStandardCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public UpdateEnvironmentalStandardHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateEnvironmentalStandardCommand request, CancellationToken cancellationToken)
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

        var annualLimit = Concentration.FromMicrograms(request.AnnualAverageLimit);
        var maxConcentration = Concentration.FromMicrograms(request.MaxAllowableConcentration);

        // standard.Update(
        //     standard.PollutantId,
        //     standard.WaterObjectType,
        //     request.ValidFrom,
        //     request.ValidTo,
        //     request.RegulatoryDocument,
        //     annualLimit,
        //     maxConcentration
        // );

        // await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}