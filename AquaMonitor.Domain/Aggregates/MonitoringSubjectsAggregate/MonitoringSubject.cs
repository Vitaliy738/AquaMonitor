using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;

public class MonitoringSubject : AggregateRoot<MonitoringSubjectId>
{
    public string Name { get; private set; }
    
    public EdrpouCode EdrpouCode { get; private set; }
    public KatottgCode KatottgCode { get; private set; }
    public EmailAddress ContactEmail { get; private set; }
    public string Address { get; private set; }
    
    public IndustryBranchId IndustryBranchId { get; private set; }

#pragma warning disable CS8618
    private MonitoringSubject() : base() { }
#pragma warning restore CS8618

    private MonitoringSubject(
        MonitoringSubjectId id,
        string name,
        EdrpouCode edrpouCode,
        KatottgCode katottgCode,
        IndustryBranchId industryBranchId,
        string address,
        EmailAddress contactEmail) : base(id)
    {
        Name = name;
        EdrpouCode = edrpouCode;
        KatottgCode = katottgCode;
        IndustryBranchId = industryBranchId;
        Address = address;
        ContactEmail = contactEmail;
    }

    public static ErrorOr<MonitoringSubject> Create(
        string name,
        EdrpouCode edrpou,
        KatottgCode katottgCode,
        IndustryBranchId industryBranchId,
        string address,
        EmailAddress contactEmail)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Errors.MonitoringSubject.EmptyName;

        return new MonitoringSubject(
            MonitoringSubjectId.CreateUnique(),
            name,
            edrpou,
            katottgCode,
            industryBranchId,
            address,
            contactEmail
        );
    }
    
    public ErrorOr<Success> Update(
        string name,
        KatottgCode katottgCode,
        IndustryBranchId industryBranchId,
        string address,
        EmailAddress contactEmail)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Errors.MonitoringSubject.EmptyName;
            
        Name = name;
        KatottgCode = katottgCode;
        IndustryBranchId = industryBranchId;
        Address = address;
        ContactEmail = contactEmail;
        
        return Result.Success;
    }
}