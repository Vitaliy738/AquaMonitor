namespace AquaMonitor.Contracts.EcologicalPermits;

public record CreateEcologicalPermitRequest(
    string PermitNumber,
    Guid MonitoringSubjectId,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    List<PermitLimitDto> Limits
);