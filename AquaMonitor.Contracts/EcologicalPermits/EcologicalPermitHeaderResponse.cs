namespace AquaMonitor.Contracts.EcologicalPermits;

public record EcologicalPermitHeaderResponse (
    Guid Id,
    string PermitNumber,
    Guid MonitoringSubjectId,
    string MonitoringSubjectName,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority
);