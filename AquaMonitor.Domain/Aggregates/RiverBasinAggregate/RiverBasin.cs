using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;
using Error = AquaMonitor.Domain.Common.Errors.Error;

namespace AquaMonitor.Domain.Aggregates.RiverBasinAggregate;

public class RiverBasin : AggregateRoot<RiverBasinId>
{
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    
#pragma warning disable CS8618
    private RiverBasin() : base() { }
#pragma warning restore CS8618

    private RiverBasin(RiverBasinId id, string code, string name, string description) 
        : base(id)
    {
        Code = code;
        Name = name;
        Description = description;
    }

    public static ErrorOr<RiverBasin> Create(string code, string name, string description)
    {
        if (string.IsNullOrWhiteSpace(code)) 
            return Error.RiverBasin.EmptyCode;
            
        if (string.IsNullOrWhiteSpace(name)) 
            return Error.RiverBasin.EmptyName;
        
        return new RiverBasin(RiverBasinId.CreateUnique(), code, name, description);
    }
    
    public ErrorOr<Success> Update(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            return Error.RiverBasin.EmptyName;
            
        Name = name;
        Description = description;
        
        this.UpdatedAt = DateTime.UtcNow;
        
        return Result.Success;
    }
}