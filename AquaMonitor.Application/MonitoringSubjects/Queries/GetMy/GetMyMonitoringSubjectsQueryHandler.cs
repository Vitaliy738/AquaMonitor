using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.MonitoringSubjects;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringSubjects.Queries.GetMy;

public class GetMyMonitoringSubjectsQueryHandler
    : IRequestHandler<GetMyMonitoringSubjectsQuery, ErrorOr<IReadOnlyList<MonitoringSubjectResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetMyMonitoringSubjectsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<ErrorOr<IReadOnlyList<MonitoringSubjectResponse>>> Handle(GetMyMonitoringSubjectsQuery request, CancellationToken cancellationToken)
    {
        var subjects = await _context.SubjectRepresentatives
            .AsNoTracking()
            .Where(r => r.UserId == request.UserId)
            .Join(
                _context.MonitoringSubjects.AsNoTracking(),
                r => r.MonitoringSubjectId,
                s => s.Id,
                (r, s) => new MonitoringSubjectResponse(
                    s.Id.Value,
                    s.Name,
                    s.EdrpouCode.Value,
                    s.KatottgCode.Value,
                    s.ContactEmail.Value,
                    s.Address,
                    s.IndustryBranchId.Value,
                    s.IndustryBranchId.Value.ToString()
                )
            )
            .ToListAsync(cancellationToken);

        return subjects;
    }
}