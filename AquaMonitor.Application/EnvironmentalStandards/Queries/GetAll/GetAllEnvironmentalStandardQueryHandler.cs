using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EnvironmentalStandards;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EnvironmentalStandards.Queries.GetAll;

public class GetAllEnvironmentalStandardQueryHandler
    : IRequestHandler<GetAllEnvironmentalStandardQuery, ErrorOr<IReadOnlyList<EnvironmentalStandardResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllEnvironmentalStandardQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<EnvironmentalStandardResponse>>> Handle(GetAllEnvironmentalStandardQuery request, CancellationToken cancellationToken)
    {
        var rawData = await _context.EnvironmentalQualityStandards
            .AsNoTracking()
            .Join(
                _context.Pollutants.AsNoTracking(),
                s => s.PollutantId,
                p => p.Id,
                (s, p) => new 
                {
                    StandardId = s.Id,
                    PollutantId = p.Id,
                    PollutantName = p.Name,
                    WaterMacroCategory = s.WaterMacroCategory,
                    ValidFrom = s.ValidFrom,
                    ValidTo = s.ValidTo,
                    RegulatoryDocument = s.RegulatoryDocument,
                    PnecLimit = s.PnecLimit,
                    AnnualAverageLimit = s.AnnualAverageLimit,
                    MaxAllowableConcentration = s.MaxAllowableConcentration,
                    BiotaLimit = s.BiotaLimit
                })
            .ToListAsync(cancellationToken);

        var responses = rawData.Select(x => new EnvironmentalStandardResponse
        (
            x.StandardId.Value,
            x.PollutantId.Value,
            x.PollutantName,
            x.WaterMacroCategory.ToString(),
            x.ValidFrom,
            x.ValidTo,
            x.RegulatoryDocument.Value,
            x.PnecLimit?.ValueMicrograms,                 // Безпечний доступ через оператор null-умовності
            x.AnnualAverageLimit?.ValueMicrograms,
            x.MaxAllowableConcentration?.ValueMicrograms,
            x.BiotaLimit?.ValueMicrograms
        )).ToList();

        return responses;
    }
}