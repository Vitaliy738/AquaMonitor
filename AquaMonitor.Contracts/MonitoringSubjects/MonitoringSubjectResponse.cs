namespace AquaMonitor.Contracts.MonitoringSubjects;

public record MonitoringSubjectResponse (
    Guid Id,
    string Name,
    string EdrpouCode,
    string KatottgCode,
    string ContactEmail,
    string Address,
    Guid IndustryBranchId,
    string IndustryBranchName
);