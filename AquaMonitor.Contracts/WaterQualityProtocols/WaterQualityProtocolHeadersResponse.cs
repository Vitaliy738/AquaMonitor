namespace AquaMonitor.Contracts.WaterQualityProtocols;

public record WaterQualityProtocolHeadersResponse(
    Guid Id,
    string ProtocolNumber,
    Guid MonitoringObjectId,
    string MonitoringObjectName,
    DateTime SamplingDate,
    DateTime AnalysisDate,
    string LaboratoryName,
    string ProtocolStatus
);