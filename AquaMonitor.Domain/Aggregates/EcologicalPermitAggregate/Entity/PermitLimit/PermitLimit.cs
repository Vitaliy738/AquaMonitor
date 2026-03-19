using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit.ValueObject;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit;

public class PermitLimit : Entity<PermitLimitId> 
{
    public EcologicalPermitId EcologicalPermitId { get; private set; }
    public WaterManagementWorkId WaterManagementWorkId { get; private set; } 
    public MonitoringObjectId MonitoringObjectId { get; private set; }
    public double VolumeLimit { get; private set; }

#pragma warning disable CS8618
    private PermitLimit() : base() { }
#pragma warning restore CS8618

    internal PermitLimit(
        EcologicalPermitId permitId, 
        WaterManagementWorkId workId, 
        double volume, 
        MonitoringObjectId objectId) : base(PermitLimitId.CreateUnique())
    {
        EcologicalPermitId = permitId;
        WaterManagementWorkId = workId;
        VolumeLimit = volume;
        MonitoringObjectId = objectId;
    }
}