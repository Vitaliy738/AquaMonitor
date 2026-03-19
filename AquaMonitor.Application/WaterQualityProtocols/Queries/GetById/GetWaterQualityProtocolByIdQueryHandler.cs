using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterQualityProtocols;
using AquaMonitor.Domain.DictionaryEntity.Reports.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterQualityProtocols.Queries.GetById;

public class GetWaterQualityProtocolByIdQueryHandler
    : IRequestHandler<GetWaterQualityProtocolByIdQuery, ErrorOr<WaterQualityProtocolResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetWaterQualityProtocolByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<WaterQualityProtocolResponse>> Handle(GetWaterQualityProtocolByIdQuery request,
        CancellationToken cancellationToken)
    {
        var protocolId = WaterQualityProtocolId.Create(request.Id);

        var protocol = await _context.WaterQualityProtocols
            .AsNoTracking()
            .Include(p => p.Results)
            .FirstOrDefaultAsync(p => p.Id == protocolId);

        if (protocol == null)
        {
            return Error.NotFound(
                code: "WaterQualityProtocol.NotFound",
                description: "Water quality protocol not found.");
        }

        var objectName = await _context.MonitoringObjects
            .AsNoTracking()
            .Where(p => p.Id == protocol.MonitoringObjectId)
            .Select(o => o.Name)
            .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(objectName))
        {
            return Error.NotFound(
                code: "MonitoringObject.NotFound",
                description: "Monitoring object not found.");
        }
        
        var pollutantIds = protocol.Results.Select(r => r.PollutantId).Distinct().ToList();

        var pollutantNames = await _context.Pollutants
            .Where(l => pollutantIds.Contains(l.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Name, cancellationToken);
        
        var pollutantCasNumbers = await _context.Pollutants
            .Where(l => pollutantIds.Contains(l.Id))
            .ToDictionaryAsync(x => x.Id, x => x.CasNumber.Value, cancellationToken);

        var pollutantEuNumbers = await _context.Pollutants
            .Where(l => pollutantIds.Contains(l.Id))
            .ToDictionaryAsync(x => x.Id, x => x?.EuNumber?.Value, cancellationToken);
        
        var pollutantStateNumbers = await _context.Pollutants
            .Where(l => pollutantIds.Contains(l.Id))
            .ToDictionaryAsync(x => x.Id, x => x.StateCode.Value, cancellationToken);
        
        var protocolResults = protocol.Results
            .Select(r => new QualityParameterResultResponse(
                r.Id.Value,
                r.PollutantId.Value,
                pollutantNames.GetValueOrDefault(r.PollutantId, "Невідомо"),
                pollutantCasNumbers.GetValueOrDefault(r.PollutantId, "Невідомо"),
                pollutantEuNumbers.GetValueOrDefault(r.PollutantId, "Невідомо"),
                pollutantStateNumbers.GetValueOrDefault(r.PollutantId, "Невідомо"),
                r.Value.ValueMicrograms,
                r.MethodologyCode,
                r.IsBelowLimitOfQuantification
            )).ToList();

        return new WaterQualityProtocolResponse(
            protocol.Id.Value,
            protocol.ProtocolNumber,
            protocol.MonitoringObjectId.Value,
            objectName,
            protocol.SamplingDate,
            protocol.AnalysisDate,
            protocol.LaboratoryName,
            protocol.Status.ToString(),
            protocolResults
        );
    }
}