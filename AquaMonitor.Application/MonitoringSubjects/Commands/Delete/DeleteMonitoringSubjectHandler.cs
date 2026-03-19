using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Delete;

public class DeleteMonitoringSubjectHandler
    : IRequestHandler<DeleteMonitoringSubjectCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public DeleteMonitoringSubjectHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(DeleteMonitoringSubjectCommand request, CancellationToken cancellationToken)
    {
        var monitoringSubjectId = MonitoringSubjectId.Create(request.Id);

        var monitoringSubject = await _context.MonitoringSubjects
            .FirstOrDefaultAsync(m => m.Id == monitoringSubjectId, cancellationToken);

        if (monitoringSubject is null)
        {
            return Error.NotFound(
                code: "MonitoringSubject.NotFound",
                description: "Monitoring subject not found.");
        }

        monitoringSubject.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}