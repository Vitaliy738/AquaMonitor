using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EcologicalPermits;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Create;

public class CreateEcologicalPermitHandler : IRequestHandler<CreateEcologicalPermitCommand, ErrorOr<EcologicalPermitIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateEcologicalPermitHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<EcologicalPermitIdResponse>> Handle(CreateEcologicalPermitCommand request, CancellationToken cancellationToken)
    {
        var subjectId = MonitoringSubjectId.Create(request.MonitoringSubjectId);

        bool subjectExists = await _context.MonitoringSubjects
            .AnyAsync(s => s.Id == subjectId, cancellationToken);

        if (!subjectExists)
        {
            return Error.NotFound(
                code: "MonitoringSubject.NotFound",
                description: "Specified Monitoring Subject does not exist.");
        }

        // TODO генерація номерів документу
        bool permitExists = await _context.EcologicalPermits
            .AnyAsync(p => p.PermitNumber.Value == request.PermitNumber, cancellationToken);

        if (permitExists)
        {
            return Error.Conflict(
                code: "EcologicalPermit.DuplicateNumber",
                description: "Permit with the specified number already exists.");
        }

        var permitNumberResult = EcologicalPermitNumber.Create(request.PermitNumber);
        if (permitNumberResult.IsError)
        {
            return permitNumberResult.Errors;
        }

        var permitNumber = permitNumberResult.Value;

        var permitResult = EcologicalPermit.Create(
            permitNumber,
            subjectId,
            request.IssueDate,
            request.ExpirationDate,
            request.IssuingAuthority
        );

        if (permitResult.IsError)
        {
            return permitResult.Errors;
        }

        var permit = permitResult.Value;

        var requestedWorkIds = request.Limits
            .Select(l => WaterManagementWorkId.Create(l.WaterManagementWorkId))
            .Distinct()
            .ToList();

        var existingWorkIdsCount = await _context.WaterManagementWorks
            .CountAsync(w => requestedWorkIds.Contains(w.Id), cancellationToken);

        if (existingWorkIdsCount != requestedWorkIds.Count)
        {
            return Error.NotFound(
                code: "WaterManagementWork.NotFound",
                description: "One or more specified Water Management Works do not exist.");
        }

        var requestedObjectIds = request.Limits
            .Select(l => MonitoringObjectId.Create(l.MonitoringObjectId))
            .Distinct()
            .ToList();

        var existingObjectIdsCount = await _context.MonitoringObjects
            .CountAsync(o => requestedObjectIds.Contains(o.Id), cancellationToken);

        if (existingObjectIdsCount != requestedObjectIds.Count)
        {
            return Error.NotFound(
                code: "MonitoringObject.NotFound",
                description: "One or more specified Monitoring Objects do not exist.");
        }

        foreach (var limitCmd in request.Limits)
        {
            var workId = WaterManagementWorkId.Create(limitCmd.WaterManagementWorkId);
            var objectId = MonitoringObjectId.Create(limitCmd.MonitoringObjectId);

            var limitResult = permit.AddLimit(workId, limitCmd.VolumeLimit, objectId);
            
            if (limitResult.IsError)
            {
                return limitResult.Errors;
            }
        }
        
        await _context.EcologicalPermits.AddAsync(permit, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new EcologicalPermitIdResponse(permit.Id.Value);
    }
}