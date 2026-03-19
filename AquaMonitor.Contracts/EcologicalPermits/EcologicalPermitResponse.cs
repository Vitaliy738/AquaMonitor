namespace AquaMonitor.Contracts.EcologicalPermits;

public record EcologicalPermitResponse (
    Guid Id,
    string PermitNumber,
    Guid MonitoringSubjectId,
    string MonitoringSubjectName,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    IList<PermitLimitResponse> Limits
);