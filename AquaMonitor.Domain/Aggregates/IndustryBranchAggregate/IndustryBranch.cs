using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;

public class IndustryBranch : AggregateRoot<IndustryBranchId>
{
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

#pragma warning disable CS8618
    private IndustryBranch() : base() { }
#pragma warning restore CS8618

    private IndustryBranch(IndustryBranchId id, string code, string name, string description) : base(id)
    {
        Code = code;
        Name = name;
        Description = description;
    }

    public static ErrorOr<IndustryBranch> Create(string code, string name, string description)
    {
        if (string.IsNullOrWhiteSpace(code)) 
            return Errors.IndustryBranch.EmptyCode;
            
        if (string.IsNullOrWhiteSpace(name)) 
            return Errors.IndustryBranch.EmptyName;
        
        return new IndustryBranch(IndustryBranchId.CreateUnique(), code, name, description);
    }
    
    public ErrorOr<Success> Update(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            return Errors.IndustryBranch.EmptyName;
            
        Name = name;
        Description = description;
        
        this.UpdatedAt = DateTime.UtcNow;
        
        return Result.Success;
    }
}