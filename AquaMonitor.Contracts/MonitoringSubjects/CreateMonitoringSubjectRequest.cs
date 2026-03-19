namespace AquaMonitor.Contracts.MonitoringSubjects;

public record CreateMonitoringSubjectRequest(
    string Name,
    string EdrpouCode,
    string KatottgCode,
    Guid IndustryBranchId,
    string Address,
    string ContactEmail
);