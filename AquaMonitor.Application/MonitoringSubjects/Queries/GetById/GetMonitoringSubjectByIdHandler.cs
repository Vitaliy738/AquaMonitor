using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.MonitoringSubjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringSubjects.Queries.GetById;

public class GetMonitoringSubjectByIdHandler
    : IRequestHandler<GetMonitoringSubjectByIdQuery, ErrorOr<MonitoringSubjectResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetMonitoringSubjectByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<MonitoringSubjectResponse>> Handle(GetMonitoringSubjectByIdQuery request, CancellationToken cancellationToken)
    {
        var monitoringSubjectId = MonitoringSubjectId.Create(request.Id);

        var response = await _context.MonitoringSubjects
            .AsNoTracking()
            .Where(m => m.Id == monitoringSubjectId)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
        {
            return Error.NotFound(
                code: "MonitoringSubject.NotFound",
                description: "Monitoring subject not found.");
        }

        return response;
    }
}