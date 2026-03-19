using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EcologicalPermits;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Queries.GetAllHeaders;

public class GetAllEcologicalPermitHeadersQueryHandler
    : IRequestHandler<GetAllEcologicalPermitHeadersQuery, ErrorOr<IReadOnlyList<EcologicalPermitHeaderResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllEcologicalPermitHeadersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<EcologicalPermitHeaderResponse>>> Handle(
        GetAllEcologicalPermitHeadersQuery request, CancellationToken cancellationToken)
    {
        var permits = await _context.EcologicalPermits
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var subjectsId = permits.Select(p => p.MonitoringSubjectId).Distinct().ToList();

        var subjects = await _context.MonitoringSubjects
            .Where(s => subjectsId.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        var response = permits.Select(p => new EcologicalPermitHeaderResponse
        (
            p.Id.Value,
            p.PermitNumber.Value,
            p.MonitoringSubjectId.Value,
            subjects.GetValueOrDefault(p.MonitoringSubjectId, "Невідомо"),
            p.IssueDate,
            p.ExpirationDate,
            p.IssuingAuthority
        )).ToList();

        return response;
    }
}