using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate;

public class EcologicalPermit : AggregateRoot<EcologicalPermitId>
{
    public EcologicalPermitNumber PermitNumber { get; private set; }
    public DateTime IssueDate { get; private set; }
    public DateTime ExpirationDate { get; private set; }
    public string IssuingAuthority { get; private set; }

    public MonitoringSubjectId MonitoringSubjectId { get; private set; }
    
    private readonly List<PermitLimit> _limits = new();
    public IReadOnlyCollection<PermitLimit> Limits => _limits.AsReadOnly();
    
#pragma warning disable CS8618
    private EcologicalPermit() : base() { }
#pragma warning restore CS8618
    
    private EcologicalPermit(
        EcologicalPermitId id,
        EcologicalPermitNumber permitNumber,
        MonitoringSubjectId subjectId,
        DateTime issueDate,
        DateTime expirationDate,
        string issuingAuthority) : base(id)
    {
        PermitNumber = permitNumber;
        MonitoringSubjectId = subjectId;
        IssueDate = issueDate;
        ExpirationDate = expirationDate;
        IssuingAuthority = issuingAuthority;
    }

    public static ErrorOr<EcologicalPermit> Create(
        EcologicalPermitNumber permitNumber,
        MonitoringSubjectId subjectId,
        DateTime issueDate,
        DateTime expirationDate,
        string issuingAuthority)
    {
        if (expirationDate <= issueDate) 
            return Errors.EcologicalPermit.InvalidDateRange;

        if (string.IsNullOrWhiteSpace(issuingAuthority))
            return Errors.EcologicalPermit.EmptyIssuingAuthority;

        return new EcologicalPermit(
            EcologicalPermitId.CreateUnique(), 
            permitNumber, 
            subjectId, 
            issueDate, 
            expirationDate, 
            issuingAuthority
        );
    }

    public ErrorOr<Success> AddLimit(WaterManagementWorkId workId, double volume, MonitoringObjectId objectId)
    {
        if (volume < 0)
            return Errors.EcologicalPermit.NegativeVolume;

        bool limitExists = _limits.Any(l => 
            l.WaterManagementWorkId == workId && 
            l.MonitoringObjectId == objectId);

        if (limitExists)
            return Errors.EcologicalPermit.DuplicateLimit;

        var limit = new PermitLimit(this.Id, workId, volume, objectId);
        _limits.Add(limit);

        return Result.Success;
    }
}