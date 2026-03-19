using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EcologicalPermits.CalculateBalance;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Enum;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetBalance;

public class GetEcologicalPermitBalancesQueryHandler
    : IRequestHandler<GetEcologicalPermitBalancesQuery, ErrorOr<IReadOnlyList<PermitBalanceResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetEcologicalPermitBalancesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<PermitBalanceResponse>>> Handle(
        GetEcologicalPermitBalancesQuery request, CancellationToken cancellationToken)
    {
        var permitQuery = _context.EcologicalPermits
            .Include(p => p.Limits)
            .AsNoTracking()
            .AsQueryable();

        if (request.PermitId.HasValue)
        {
            var permitId = EcologicalPermitId.Create(request.PermitId.Value);
            permitQuery = permitQuery.Where(p => p.Id == permitId);
        }

        if (request.ActiveSubjectId.HasValue)
        {
            var subjectId = MonitoringSubjectId.Create(request.ActiveSubjectId.Value);
            permitQuery = permitQuery.Where(p => p.MonitoringSubjectId == subjectId);
        }

        var targetDateStart = new DateTime(request.CalculationYear, 1, 1).ToUniversalTime();
        var targetDateEnd = new DateTime(request.CalculationYear, 12, 31, 23, 59, 59).ToUniversalTime();

        permitQuery = permitQuery.Where(p =>
            p.IssueDate <= targetDateEnd && p.ExpirationDate >= targetDateStart);

        var permits = await permitQuery.ToListAsync(cancellationToken);

        if (!permits.Any())
        {
            return new List<PermitBalanceResponse>();
        }

        var subjectIds = permits.Select(p => p.MonitoringSubjectId).Distinct().ToList();

        var reports = await _context.WaterUsageReports
            .Include(r => r.Records)
            .AsNoTracking()
            .Where(r => subjectIds.Contains(r.MonitoringSubjectId)
                        && r.ReportingPeriodEnd.Year == request.CalculationYear
                        && r.ReportStatus != ReportStatus.Draft)
            .ToListAsync(cancellationToken);

        var allRecordsForYear = reports.SelectMany(r => r.Records).ToList();

        var allLimits = permits.SelectMany(p => p.Limits).ToList();
        var objectIds = allLimits.Select(l => l.MonitoringObjectId).Distinct().ToList();
        var workIds = allLimits.Select(l => l.WaterManagementWorkId).Distinct().ToList();

        var objectNames = await _context.MonitoringObjects
            .Where(o => objectIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, o => o.Name, cancellationToken);

        var workNames = await _context.WaterManagementWorks
            .Where(w => workIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.Name, cancellationToken);

        var result = new List<PermitBalanceResponse>();

        foreach (var permit in permits)
        {
            var objectBalances = new List<ObjectBalanceResponse>();
            var groupedLimits = permit.Limits.GroupBy(l => l.MonitoringObjectId);

            foreach (var objectGroup in groupedLimits)
            {
                var objectId = objectGroup.Key;
                var objectName = objectNames.GetValueOrDefault(objectId, "Невідомо");

                var worksBalance = new List<WorkTypeBalanceResponse>();

                foreach (var limit in objectGroup)
                {
                    var usedVolume = allRecordsForYear
                        .Where(r => r.PermitLimitId == limit.Id)
                        .Sum(r => r.Volume);

                    var remainingVolume = limit.VolumeLimit - usedVolume;

                    var workName = workNames.GetValueOrDefault(limit.WaterManagementWorkId, "Невідомо");

                    worksBalance.Add(new WorkTypeBalanceResponse(
                        limit.WaterManagementWorkId.Value,
                        workName,
                        limit.VolumeLimit,
                        usedVolume,
                        remainingVolume
                    ));
                }

                objectBalances.Add(new ObjectBalanceResponse(
                    objectId.Value,
                    objectName,
                    worksBalance
                ));
            }

            result.Add(new PermitBalanceResponse(
                permit.Id.Value,
                permit.PermitNumber.Value,
                request.CalculationYear,
                objectBalances
            ));
        }

        return result;
    }
}