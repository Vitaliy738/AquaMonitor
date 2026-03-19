namespace AquaMonitor.Contracts.EcologicalPermits.CalculateBalance;

public record WorkTypeBalanceResponse(
    Guid WorkTypeId,
    string WorkTypeName,
    double AllowedVolume,
    double UsedVolume,
    double RemainingVolume
);