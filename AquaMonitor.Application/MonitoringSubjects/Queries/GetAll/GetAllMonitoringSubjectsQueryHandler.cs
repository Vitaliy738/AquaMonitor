using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.MonitoringSubjects;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringSubjects.Queries.GetAll;

public class GetAllMonitoringSubjectsQueryHandler
    : IRequestHandler<GetAllMonitoringSubjectsQuery, ErrorOr<IReadOnlyList<MonitoringSubjectResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllMonitoringSubjectsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<MonitoringSubjectResponse>>> Handle(GetAllMonitoringSubjectsQuery request, CancellationToken cancellationToken)
    {
        var response = await _context.MonitoringSubjects
            .AsNoTracking()
            .Join(
                _context.IndustryBranches,
                m => m.IndustryBranchId,
                b => b.Id,
                (m, b) => new MonitoringSubjectResponse(
                    m.Id.Value,
                    m.Name,
                    m.EdrpouCode.Value, 
                    m.KatottgCode.Value,
                    m.ContactEmail.Value, 
                    m.Address,
                    m.IndustryBranchId.Value,
                    b.Name))
            .ToListAsync(cancellationToken);

        return response;
    }
}