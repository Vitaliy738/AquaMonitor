using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.PollutantAggregate;

public class Pollutant : AggregateRoot<PollutantId>
{
    public StatePollutantCode StateCode { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }

    public CasNumber CasNumber { get; private set; } 
    public EuNumber? EuNumber { get; private set; }

    public bool IsPriorityHazardous { get; private set; }
    
#pragma warning disable CS8618
    private Pollutant() : base() { }
#pragma warning restore CS8618

    private Pollutant(
        PollutantId id, 
        StatePollutantCode stateCode,
        string name, 
        string? description,
        CasNumber casNumber, 
        EuNumber? euNumber, 
        bool isPriorityHazardous) : base(id)
    {
        StateCode = stateCode;
        Name = name;
        CasNumber = casNumber;
        EuNumber = euNumber;
        IsPriorityHazardous = isPriorityHazardous;
        Description = description;
    }

    public static ErrorOr<Pollutant> Create(
        StatePollutantCode stateCode,
        string name, 
        string? description,
        CasNumber casNumber, 
        EuNumber? euNumber, 
        bool isPriorityHazardous)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            return Errors.Pollutant.EmptyName;
        
        return new Pollutant(
            PollutantId.CreateUnique(), 
            stateCode,
            name, 
            description, 
            casNumber, 
            euNumber, 
            isPriorityHazardous
        );
    }
    
    public ErrorOr<Success> Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            return Errors.Pollutant.EmptyName;

        Name = name;
        Description = description;
        
        return Result.Success;
    }
    
    public void UpdateHazardStatus(bool isHazardous)
    {
        IsPriorityHazardous = isHazardous;
    }
}