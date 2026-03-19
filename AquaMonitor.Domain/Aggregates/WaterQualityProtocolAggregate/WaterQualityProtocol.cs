using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Enum;
using AquaMonitor.Domain.DictionaryEntity.Reports.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate;

public class WaterQualityProtocol : AggregateRoot<WaterQualityProtocolId>
{
    public string ProtocolNumber { get; private set; }

    public MonitoringObjectId MonitoringObjectId { get; private set; }
    
    public DateTime SamplingDate { get; private set; }
    public DateTime AnalysisDate { get; private set; }

    public string LaboratoryName { get; private set; }

    public ReportStatus Status { get; private set; }

    private readonly List<QualityParameterResult> _results = new();
    public IReadOnlyCollection<QualityParameterResult> Results => _results.AsReadOnly();

#pragma warning disable CS8618
    private WaterQualityProtocol() : base()
    {
        
    }
#pragma warning restore CS8618

    private WaterQualityProtocol(
        WaterQualityProtocolId id,
        string protocolNumber,
        MonitoringObjectId monitoringObjectId,
        DateTime samplingDate,
        DateTime analysisDate,
        string laboratoryName) : base(id)
    {
        ProtocolNumber = protocolNumber;
        MonitoringObjectId = monitoringObjectId;
        SamplingDate = samplingDate;
        AnalysisDate = analysisDate;
        LaboratoryName = laboratoryName;
        Status = ReportStatus.Draft;
    }

    public static WaterQualityProtocol Create(
        string protocolNumber,
        MonitoringObjectId monitoringObjectId,
        DateTime samplingDate,
        DateTime analysisDate,
        string laboratoryName)
    {
        if (samplingDate > analysisDate)
            throw new Exception("The date of sample collection cannot be later than the date of analysis.");

        return new(
            WaterQualityProtocolId.CreateUnique(),
            protocolNumber,
            monitoringObjectId,
            samplingDate,
            analysisDate,
            laboratoryName);
    }

    public void AddResult(
        PollutantId pollutantId, 
        Concentration value, 
        string methodologyCode, 
        bool isBelowLoQ)
    {
        EnsureIsDraft();

        if (_results.Any(r => r.PollutantId == pollutantId))
            throw new Exception("Результат для цієї речовини вже існує в протоколі.");

        var result = new QualityParameterResult(this.Id, pollutantId, value, methodologyCode, isBelowLoQ);
        _results.Add(result);
    }

    public void RemoveResult(QualityParameterResultId resultId)
    {
        EnsureIsDraft();

        var result = _results.FirstOrDefault(r => r.Id == resultId);
        if (result == null)
        {
            throw new Exception("Record not found.");
        }

        _results.Remove(result);
    }

    public void UpdateResult(
        QualityParameterResultId resultId, 
        Concentration newValue, 
        string newMethodology, 
        bool isBelowLoQ)
    {
        EnsureIsDraft();

        var result = _results.FirstOrDefault(r => r.Id == resultId);
        if (result == null)
        {
            throw new Exception("Record not found.");
        }

        result.Update(newValue, newMethodology, isBelowLoQ);
    }

    public void Submit()
    {
        EnsureIsDraft();
        
        if (!_results.Any()) 
            throw new Exception("You cannot submit an empty report.");
            
        Status = ReportStatus.Submitted;
    }

    private void EnsureIsDraft()
    {
        if (Status != ReportStatus.Draft)
            throw new Exception("Changes are not allowed. The report has already been submitted or archived.");
    }
}