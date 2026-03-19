using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.MonitoringSubjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Create;

public class CreateMonitoringSubjectHandler : IRequestHandler<CreateMonitoringSubjectCommand, ErrorOr<MonitoringSubjectIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateMonitoringSubjectHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<MonitoringSubjectIdResponse>> Handle(CreateMonitoringSubjectCommand request, CancellationToken cancellationToken)
    {
        var industryBranchId = IndustryBranchId.Create(request.IndustryBranchId);

        bool branchExists = await _context.IndustryBranches
            .AnyAsync(i => i.Id == industryBranchId, cancellationToken);

        if (!branchExists)
        {
            return Error.NotFound(
                code: "IndustryBranch.NotFound",
                description: "Specified Industry Branch does not exist.");
        }

        bool edrpouExists = await _context.MonitoringSubjects
            .AnyAsync(m => m.EdrpouCode.Value == request.EdrpouCode, cancellationToken);

        if (edrpouExists)
        {
            return Error.Conflict(
                code: "MonitoringSubject.DuplicateEdrpou",
                description: "Monitoring subject with the specified EDRPOU already exists.");
        }

        var edrpouResult = EdrpouCode.Create(request.EdrpouCode);
        if (edrpouResult.IsError)
        {
            return edrpouResult.Errors;
        }

        var edrpou = edrpouResult.Value;
        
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

        var monitoringSubjectResult = MonitoringSubject.Create(
            request.Name,
            edrpou,
            katottg,
            industryBranchId,
            request.Address,
            email
        );

        if (monitoringSubjectResult.IsError)
        {
            return monitoringSubjectResult.Errors;
        }

        var monitoringSubject = monitoringSubjectResult.Value;

        await _context.MonitoringSubjects.AddAsync(monitoringSubject, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new MonitoringSubjectIdResponse(monitoringSubject.Id.Value);
    }
}