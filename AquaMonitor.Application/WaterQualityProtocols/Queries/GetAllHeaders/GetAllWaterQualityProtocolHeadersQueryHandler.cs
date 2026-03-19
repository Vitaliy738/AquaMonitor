using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterQualityProtocols;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterQualityProtocols.Queries.GetAllHeaders;

public class GetAllWaterQualityProtocolHeadersQueryHandler
    : IRequestHandler<GetAllWaterQualityProtocolHeadersQuery, ErrorOr<IReadOnlyList<WaterQualityProtocolHeadersResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllWaterQualityProtocolHeadersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<IReadOnlyList<WaterQualityProtocolHeadersResponse>>> Handle(GetAllWaterQualityProtocolHeadersQuery request, CancellationToken cancellationToken)
    {
        var waterQualityProtocols = await _context.WaterQualityProtocols
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var objectIds = waterQualityProtocols.Select(p => p.MonitoringObjectId).Distinct().ToList();

        var objects = await _context.MonitoringObjects
            .Where(s => objectIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        var response = waterQualityProtocols.Select(p => new WaterQualityProtocolHeadersResponse
        (
            p.Id.Value,
            p.ProtocolNumber,
            p.MonitoringObjectId.Value,
            objects.GetValueOrDefault(p.MonitoringObjectId, "Невідомо"),
            p.SamplingDate,
            p.AnalysisDate,
            p.LaboratoryName,
            p.Status.ToString()
        )).ToList();

        return response;
    }
}