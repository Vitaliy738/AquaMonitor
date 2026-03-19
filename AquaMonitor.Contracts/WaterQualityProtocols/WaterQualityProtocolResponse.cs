namespace AquaMonitor.Contracts.WaterQualityProtocols;

public record WaterQualityProtocolResponse(
    Guid Id,
    string ProtocolNumber,
    Guid MonitoringObjectId,
    string MonitoringObjectName,
    DateTime SamplingDate,
    DateTime AnalysisDate,
    string LaboratoryName,
    string ProtocolStatus,
    IReadOnlyList<QualityParameterResultResponse> Results
);