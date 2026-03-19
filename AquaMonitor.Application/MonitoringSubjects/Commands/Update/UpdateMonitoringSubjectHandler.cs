using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Update;

public class UpdateMonitoringSubjectHandler : IRequestHandler<UpdateMonitoringSubjectCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public UpdateMonitoringSubjectHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(UpdateMonitoringSubjectCommand request, CancellationToken cancellationToken)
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

        var industryBranchId = IndustryBranchId.Create(request.IndustryBranchId);

        bool branchExists = await _context.IndustryBranches
            .AnyAsync(i => i.Id == industryBranchId, cancellationToken);

        if (!branchExists)
        {
            return Error.NotFound(
                code: "IndustryBranch.NotFound",
                description: "Specified Industry Branch does not exist.");
        }
        
        var katottgResult = KatottgCode.Create(request.KatottgCode);
        if (katottgResult.IsError)
        {
            return katottgResult.Errors;
        }

        var katottg = katottgResult.Value;

        var emailResult = EmailAddress.Create(request.ContactEmail);
        if (emailResult.IsError)
        {
            return emailResult.Errors;
        }

        var email = emailResult.Value;

        var updateResult = monitoringSubject.Update(
            request.Name,
            katottg,
            industryBranchId,
            request.Address,
            email
        );

        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}