namespace AquaMonitor.Contracts.WaterUsageReports;

public record WaterUsageReportResponse(
    Guid Id,
    string Name,
    string Description,
    string ReportNumber,
    DateTime SubmissionDate,
    DateTime ReportingPeriodStart,
    DateTime ReportingPeriodEnd,
    Guid MonitoringSubjectId,
    string MonitoringSubjectName,
    string ReportStatus,
    IList<WaterUsageRecordResponse> Records
);