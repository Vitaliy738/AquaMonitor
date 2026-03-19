using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EcologicalPermits;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetMy;

public class GetMyEcologicalPermitHeadersQueryHandler
    : IRequestHandler<GetMyEcologicalPermitHeadersQuery, ErrorOr<IReadOnlyList<EcologicalPermitHeaderResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetMyEcologicalPermitHeadersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<IReadOnlyList<EcologicalPermitHeaderResponse>>> Handle(GetMyEcologicalPermitHeadersQuery request, CancellationToken cancellationToken)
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
        
        var permits = await _context.EcologicalPermits
            .AsNoTracking()
            .Where(p => p.MonitoringSubjectId == subjectId)
            .ToListAsync(cancellationToken);
        
        var response = permits.Select(p => new EcologicalPermitHeaderResponse
        (
            p.Id.Value,
            p.PermitNumber.Value,
            p.MonitoringSubjectId.Value,
            subjectName,
            p.IssueDate,
            p.ExpirationDate,
            p.IssuingAuthority
        )).ToList();

        return response;
    }
}