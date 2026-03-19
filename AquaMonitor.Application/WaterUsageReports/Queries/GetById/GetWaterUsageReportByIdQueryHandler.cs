using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterUsageReports;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterUsageReports.Queries.GetById;

public class GetWaterUsageReportByIdQueryHandler
    : IRequestHandler<GetWaterUsageReportByIdQuery, ErrorOr<WaterUsageReportResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetWaterUsageReportByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<WaterUsageReportResponse>> Handle(GetWaterUsageReportByIdQuery request, CancellationToken cancellationToken)
    {
        var reportId = WaterUsageReportId.Create(request.Id);

        var query = _context.WaterUsageReports
            .Include(p => p.Records)
            .AsNoTracking()
            .Where(p => p.Id == reportId);

        if (request.ActiveSubjectId.HasValue)
        {
            var subjectId = MonitoringSubjectId.Create(request.ActiveSubjectId.Value);
            query = query.Where(p => p.MonitoringSubjectId == subjectId);
        }

        var report = await query.FirstOrDefaultAsync(cancellationToken);

        if (report is null)
        {
            return Error.NotFound(
                code: "WaterUsageReport.NotFound",
                description: "Water usage report not found or access denied.");
        }

        var subjectName = await _context.MonitoringSubjects
            .Where(s => s.Id == report.MonitoringSubjectId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken);

        if (subjectName is null)
        {
            return Error.NotFound(
                code: "MonitoringSubject.NotFound",
                description: "Associated monitoring subject not found.");
        }

        var limitIds = report.Records.Select(l => l.PermitLimitId).Distinct().ToList();
        var workIds = report.Records.Select(l => l.WaterManagementWorkId).Distinct().ToList();
        var objectIds = report.Records.Select(l => l.MonitoringObjectId).Distinct().ToList();

        var permitNumbers = await _context.PermitLimits
            .Where(pl => limitIds.Contains(pl.Id))
            .Join(
                _context.EcologicalPermits,
                pl => pl.EcologicalPermitId,
                ep => ep.Id,
                (pl, ep) => new { LimitId = pl.Id, PermitNumber = ep.PermitNumber.Value }
            )
            .ToDictionaryAsync(x => x.LimitId, x => x.PermitNumber, cancellationToken);
        
        var workNames = await _context.WaterManagementWorks
            .Where(w => workIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.Name, cancellationToken);

        var objectNames = await _context.MonitoringObjects
            .Where(o => objectIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, o => o.Name, cancellationToken);

        var recordsResponse = report.Records.Select(r => new WaterUsageRecordResponse(
            report.Id.Value,
            r.MonitoringObjectId.Value,
            objectNames.GetValueOrDefault(r.MonitoringObjectId, "Невідомо"),
            r.WaterManagementWorkId.Value,
            workNames.GetValueOrDefault(r.WaterManagementWorkId, "Невідомо"),
            r.PermitLimitId.Value,
            permitNumbers.GetValueOrDefault(r.PermitLimitId, "Невідомо"),
            r.RecordedFlowDirection.ToString(),
            r.RecordedSourceType.ToString(),
            r.Volume
        )).ToList();

        return new WaterUsageReportResponse(
            report.Id.Value,
            report.Name,
            report.Description,
            report.ReportNumber,
            report.SubmissionDate,
            report.ReportingPeriodStart,
            report.ReportingPeriodEnd,
            report.MonitoringSubjectId.Value,
            subjectName,
            report.ReportStatus.ToString(),
            recordsResponse
        );
    }
}