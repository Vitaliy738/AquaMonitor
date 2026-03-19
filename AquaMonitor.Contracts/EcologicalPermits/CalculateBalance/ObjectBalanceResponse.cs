namespace AquaMonitor.Contracts.EcologicalPermits.CalculateBalance;

public record ObjectBalanceResponse(
    Guid MonitoringObjectId,
    string ObjectName,
    IReadOnlyList<WorkTypeBalanceResponse> Works
);