using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterUsageReports;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterUsageReports.Queries.GetAllHeaders;

public class GetAllWaterUsageHeadersQueryHandler
    : IRequestHandler<GetAllWaterUsageHeadersQuery, ErrorOr<IReadOnlyList<WaterUsageReportHeaderResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllWaterUsageHeadersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<WaterUsageReportHeaderResponse>>> Handle(GetAllWaterUsageHeadersQuery request,
        CancellationToken cancellationToken)
    {
        var waterUsageReports = await _context.WaterUsageReports
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var subjectsId = waterUsageReports.Select(p => p.MonitoringSubjectId).Distinct().ToList();

        var subjects = await _context.MonitoringSubjects
            .Where(s => subjectsId.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        var response = waterUsageReports.Select(p => new WaterUsageReportHeaderResponse
        (
            p.Id.Value,
            p.Name,
            p.Description,
            p.ReportNumber,
            p.SubmissionDate,
            p.ReportingPeriodStart,
            p.ReportingPeriodEnd,
            p.MonitoringSubjectId.Value,
            subjects.GetValueOrDefault(p.MonitoringSubjectId, "Невідомо"),
            p.ReportStatus.ToString()
        )).ToList();

        return response;
    }
}