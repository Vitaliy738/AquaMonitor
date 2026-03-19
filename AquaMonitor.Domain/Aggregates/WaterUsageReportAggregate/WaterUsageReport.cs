using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit.ValueObject;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate;

public sealed class WaterUsageReport : AggregateRoot<WaterUsageReportId>
{
    private readonly List<WaterUsageRecord> _records = new();
    
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string ReportNumber { get; private set; }
    
    public DateTime SubmissionDate { get; private set; }
    public DateTime ReportingPeriodStart { get; private set; }
    public DateTime ReportingPeriodEnd { get; private set; }
    
    public MonitoringSubjectId MonitoringSubjectId { get; private set; }
    public ReportStatus ReportStatus { get; private set; }
    
    public IReadOnlyCollection<WaterUsageRecord> Records => _records.AsReadOnly();

    public double TotalVolume => _records.Sum(x => x.Volume);

#pragma warning disable CS8618
    private WaterUsageReport() : base()
    {
        
    }
#pragma warning restore CS8618

    private WaterUsageReport(
        WaterUsageReportId id,
        string name,
        string description,
        string reportNumber,
        DateTime periodStart,
        DateTime periodEnd,
        MonitoringSubjectId subjectId)
        : base(id)
    {
        Name = name;
        Description = description;
        ReportNumber = reportNumber;
        ReportingPeriodStart = periodStart;
        ReportingPeriodEnd = periodEnd;
        MonitoringSubjectId = subjectId;
        
        ReportStatus = ReportStatus.Draft;
        SubmissionDate = DateTime.MinValue;
    }

    public static WaterUsageReport Create(
        string name,
        string description,
        string reportNumber,
        DateTime periodStart,
        DateTime periodEnd,
        MonitoringSubjectId subjectId)
    {
        if (periodStart >= periodEnd) 
            throw new Exception("The period is specified incorrectly.");

        return new(
            WaterUsageReportId.CreateUnique(), 
            name, 
            description, 
            reportNumber, 
            periodStart, 
            periodEnd, 
            subjectId);
    }

    public void AddRecord(
        MonitoringObjectId objectId,
        WaterManagementWorkId workId,
        PermitLimitId permitLimitId,
        FlowDirection flowDirection,
        SourceType sourceType,
        double volume)
    {
        EnsureIsDraft();

        // Тут можна додати перевірку на дублікати (наприклад, одна робота на одному об'єкті двічі)
        // if (_records.Any(x => x.MonitoringObjectId == objectId && x.WaterManagementWorkId == workId)) ...

        var record = new WaterUsageRecord(this.Id, objectId, workId, permitLimitId, flowDirection, sourceType, volume);
        _records.Add(record);
    }

    public void RemoveRecord(WaterUsageRecordId recordId)
    {
        EnsureIsDraft();

        var record = _records.FirstOrDefault(x => x.Id == recordId);
        if (record is null) 
            throw new Exception("Record not found.");

        _records.Remove(record);
    }

    public void UpdateRecordVolume(WaterUsageRecordId recordId, double newVolume)
    {
        EnsureIsDraft();

        var record = _records.FirstOrDefault(x => x.Id == recordId);
        if (record is null) 
            throw new Exception("Record not found.");

        record.UpdateVolume(newVolume);
    }

    public void Submit()
    {
        EnsureIsDraft();
        
        if (!_records.Any()) 
            throw new Exception("You cannot submit an empty report.");

        ReportStatus = ReportStatus.Submitted;
        SubmissionDate = DateTime.UtcNow;
    }

    private void EnsureIsDraft()
    {
        if (ReportStatus != ReportStatus.Draft)
            throw new Exception("Changes are not allowed. The report has already been submitted or archived.");
    }
}