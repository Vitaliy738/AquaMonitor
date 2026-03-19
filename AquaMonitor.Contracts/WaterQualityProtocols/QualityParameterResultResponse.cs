namespace AquaMonitor.Contracts.WaterQualityProtocols;

public record QualityParameterResultResponse(
    Guid Id,
    Guid PollutantId,
    string PollutantName,
    string CasNumber,
    string? EuNumber,
    string StateCode,
    double Concentration,
    string MethodologyCode,
    bool IsBelowLimitOfQuantification
);