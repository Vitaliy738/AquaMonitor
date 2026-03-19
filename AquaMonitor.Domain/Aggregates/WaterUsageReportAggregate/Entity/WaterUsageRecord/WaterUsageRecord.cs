using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit.ValueObject;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord;

public class WaterUsageRecord : Entity<WaterUsageRecordId>
{
    public WaterUsageReportId WaterUsageReportId { get; private set; }
    public MonitoringObjectId MonitoringObjectId { get; private set; }
    public WaterManagementWorkId WaterManagementWorkId { get; private set; }
    public PermitLimitId PermitLimitId { get; private set; }
    
    public FlowDirection RecordedFlowDirection { get; private set; }
    public SourceType RecordedSourceType { get; private set; }

    public double Volume { get; private set; }

#pragma warning disable CS8618
    private WaterUsageRecord() : base()
    {
        
    }
#pragma warning restore CS8618

    internal WaterUsageRecord(
        WaterUsageReportId reportId,
        MonitoringObjectId objectId,
        WaterManagementWorkId workId,
        PermitLimitId permitLimitId,
        FlowDirection recordedFlowDirection, 
        SourceType recordedSourceType, 
        double volume)
        : base(WaterUsageRecordId.CreateUnique())
    {
        if (volume < 0) 
            throw new Exception("The volume of water cannot be negative.");

        WaterUsageReportId = reportId;
        MonitoringObjectId = objectId;
        WaterManagementWorkId = workId;
        PermitLimitId = permitLimitId;
        Volume = volume;
        RecordedFlowDirection = recordedFlowDirection;
        RecordedSourceType = recordedSourceType;
    }

    internal void UpdateVolume(double newVolume)
    {
        if (newVolume < 0) 
            throw new Exception("The volume of water cannot be negative.");
        Volume = newVolume;
    }
}