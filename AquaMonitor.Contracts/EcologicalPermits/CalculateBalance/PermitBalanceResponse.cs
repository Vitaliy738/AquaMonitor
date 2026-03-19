namespace AquaMonitor.Contracts.EcologicalPermits.CalculateBalance;

public record PermitBalanceResponse(
    Guid PermitId,
    string PermitNumber,
    int CalculationYear,
    IReadOnlyList<ObjectBalanceResponse> Objects
);