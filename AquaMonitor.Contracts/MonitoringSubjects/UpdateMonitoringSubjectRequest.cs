namespace AquaMonitor.Contracts.MonitoringSubjects;

public record UpdateMonitoringSubjectRequest(
    string Name,
    Guid IndustryBranchId,
    string KatottgCode,
    string Address,
    string ContactEmail
);