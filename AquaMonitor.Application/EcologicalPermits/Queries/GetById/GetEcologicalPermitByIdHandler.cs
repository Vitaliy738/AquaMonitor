using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EcologicalPermits;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetById;

public class GetEcologicalPermitByIdHandler 
    : IRequestHandler<GetEcologicalPermitByIdQuery, ErrorOr<EcologicalPermitResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetEcologicalPermitByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<EcologicalPermitResponse>> Handle(GetEcologicalPermitByIdQuery request,
        CancellationToken cancellationToken)
    {
        var permitId = EcologicalPermitId.Create(request.Id);

        var query = _context.EcologicalPermits
            .Include(p => p.Limits)
            .AsNoTracking()
            .Where(p => p.Id == permitId);

        if (request.SubjectId.HasValue)
        {
            var subjectId = MonitoringSubjectId.Create(request.SubjectId.Value);
            query = query.Where(p => p.MonitoringSubjectId == subjectId);
        }

        var permit = await query.FirstOrDefaultAsync(cancellationToken);

        if (permit is null)
        {
            return Error.NotFound(
                code: "EcologicalPermit.NotFound",
                description: "Ecological permit not found or access denied.");
        }

        var subjectName = await _context.MonitoringSubjects
            .Where(s => s.Id == permit.MonitoringSubjectId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken);

        if (subjectName is null)
        {
            return Error.NotFound(
                code: "MonitoringSubject.NotFound",
                description: "Associated monitoring subject not found.");
        }

        var workIds = permit.Limits.Select(l => l.WaterManagementWorkId).Distinct().ToList();
        var objectIds = permit.Limits.Select(l => l.MonitoringObjectId).Distinct().ToList();

        var workNames = await _context.WaterManagementWorks
            .Where(w => workIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.Name, cancellationToken);

        var objectNames = await _context.MonitoringObjects
            .Where(o => objectIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, o => o.Name, cancellationToken);

        var limitsResponse = permit.Limits.Select(l => new PermitLimitResponse(
            l.Id.Value,
            l.WaterManagementWorkId.Value,
            workNames.GetValueOrDefault(l.WaterManagementWorkId, "Невідомо"),
            l.VolumeLimit,
            l.MonitoringObjectId.Value,
            objectNames.GetValueOrDefault(l.MonitoringObjectId, "Невідомо")
        )).ToList();

        return new EcologicalPermitResponse(
            permit.Id.Value,
            permit.PermitNumber.Value,
            permit.MonitoringSubjectId.Value,
            subjectName,
            permit.IssueDate,
            permit.ExpirationDate,
            permit.IssuingAuthority,
            limitsResponse
        );
    }
}