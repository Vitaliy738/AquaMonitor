namespace AquaMonitor.Contracts.WaterUsageReports;

public record WaterUsageRecordResponse(
    Guid WaterUsageReportId,
    Guid MonitoringObjectId,
    string MonitoringObjectName,
    Guid WaterManagementWorkId,
    string WaterManagementWorkName,
    Guid PermitLimitId,
    string PermitLimitNumber,
    string RecordedFlowDirection,
    string RecordedSourceType,
    double Volume
);