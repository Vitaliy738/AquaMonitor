using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterUsageReports;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterUsageReports.Queries.GetMy;

public class GetMyWaterUsageReportHeadersQueryHandler
    : IRequestHandler<GetMyWaterUsageReportHeadersQuery, ErrorOr<IReadOnlyList<WaterUsageReportHeaderResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetMyWaterUsageReportHeadersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<WaterUsageReportHeaderResponse>>> Handle(
        GetMyWaterUsageReportHeadersQuery request, CancellationToken cancellationToken)
    {
        var subjectId = MonitoringSubjectId.Create(request.SubjectId);

        var subjectName = await _context.MonitoringSubjects
            .Where(s => s.Id == subjectId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken);

        if (subjectName is null)
        {
            return Error.NotFound(
                code: "MonitoringSubject.NotFound",
                description: "Monitoring subject not found.");
        }

        var reports = await _context.WaterUsageReports
            .AsNoTracking()
            .Where(r => r.MonitoringSubjectId == subjectId)
            .OrderByDescending(r => r.ReportingPeriodEnd)
            .Select(r => new WaterUsageReportHeaderResponse(
                r.Id.Value,
                r.Name,
                r.Description,
                r.ReportNumber,
                r.SubmissionDate,
                r.ReportingPeriodStart,
                r.ReportingPeriodEnd,
                r.MonitoringSubjectId.Value,
                subjectName,
                r.ReportStatus.ToString()
            ))
            .ToListAsync(cancellationToken);

        return reports;
    }
}