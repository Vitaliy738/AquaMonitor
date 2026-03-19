using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EnvironmentalStandards;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EnvironmentalStandards.Queries.GetById;

public class GetEnvironmentalStandardByIdHandler
    : IRequestHandler<GetEnvironmentalStandardByIdQuery, ErrorOr<EnvironmentalStandardResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetEnvironmentalStandardByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<EnvironmentalStandardResponse>> Handle(GetEnvironmentalStandardByIdQuery request, CancellationToken cancellationToken)
    {
        var standardId = EnvironmentalQualityStandardId.Create(request.Id);

        var data = await _context.EnvironmentalQualityStandards
            .AsNoTracking()
            .Where(s => s.Id == standardId)
            .Join(
                _context.Pollutants,
                s => s.PollutantId,
                p => p.Id,
                (s, p) => new
                {
                    Standard = s,
                    PollutantName = p.Name
                })
            .FirstOrDefaultAsync(cancellationToken);

        if (data is null)
        {
            return Error.NotFound(
                code: "EnvironmentalStandard.NotFound",
                description: "Environmental standard not found.");
        }

        var s = data.Standard;

        return new EnvironmentalStandardResponse(
            s.Id.Value,
            s.PollutantId.Value,
            data.PollutantName,
            s.WaterMacroCategory.ToString(), 
            s.ValidFrom,
            s.ValidTo,
            s.RegulatoryDocument.Value,
            s.PnecLimit != null ? s.PnecLimit.ValueMicrograms : null,
            s.AnnualAverageLimit != null ? s.AnnualAverageLimit.ValueMicrograms : null,
            s.MaxAllowableConcentration != null ? s.MaxAllowableConcentration.ValueMicrograms : null,
            s.BiotaLimit != null ? s.BiotaLimit.ValueMicrograms : null
        );
    }
}