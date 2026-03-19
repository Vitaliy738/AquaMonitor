using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate;

public class WaterManagementWork : AggregateRoot<WaterManagementWorkId>
{
    public WaterManagementWorkCode Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    
    public FlowDirection FlowDirection { get; private set; }
    public SourceType SourceType { get; private set; }

#pragma warning disable CS8618
    private WaterManagementWork() : base() { }
#pragma warning restore CS8618

    private WaterManagementWork(
        WaterManagementWorkId id, 
        WaterManagementWorkCode code,
        string name,
        string description,
        FlowDirection flowDirection, 
        SourceType sourceType) : base(id)
    {
        Code = code;
        Name = name;
        Description = description;
        FlowDirection = flowDirection;
        SourceType = sourceType;
    }

    public static ErrorOr<WaterManagementWork> Create(
        WaterManagementWorkCode code,
        string name,
        string description,
        FlowDirection flowDirection, 
        SourceType sourceType)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Errors.WaterManagementWork.EmptyName;

        return new WaterManagementWork(
            WaterManagementWorkId.CreateUnique(), 
            code,
            name,
            description,
            flowDirection, 
            sourceType
        );
    }
    
    public ErrorOr<Success> Update(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Errors.WaterManagementWork.EmptyName;
        
        Name = name;
        Description = description;

        return Result.Success;
    }
}