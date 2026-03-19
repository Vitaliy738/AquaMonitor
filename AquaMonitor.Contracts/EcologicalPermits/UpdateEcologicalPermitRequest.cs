namespace AquaMonitor.Contracts.EcologicalPermits;

public record UpdateEcologicalPermitRequest(
    string PermitNumber,
    DateTime IssueDate,
    DateTime ExpirationDate,
    string IssuingAuthority,
    List<PermitLimitDto> Limits
);