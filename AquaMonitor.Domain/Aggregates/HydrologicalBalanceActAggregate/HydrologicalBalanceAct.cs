using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.Entity;
using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Enum;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate;

public class HydrologicalBalanceAct : AggregateRoot<HydrologicalBalanceActId>
{
    public MonitoringObjectId MonitoringObjectId { get; private set; }
    
    public DateTime PeriodStart { get; private set; }
    public DateTime PeriodEnd { get; private set; }
    public DateTime CalculationDate { get; private set; }

    // --- ФАКТ №1: ЗАМІРИ (Ручне введення - Рейка) ---
    public double ActualVolumeStart { get; private set; }
    public double ActualVolumeEnd { get; private set; }

    // --- ФАКТ №2: ДАНІ ЗІ ЗВІТІВ (Автоматичний розрахунок) ---
    public double TotalIndustrialWithdrawal { get; private set; }
    public double TotalIndustrialDischarge { get; private set; } 
    
    // Дифузне (Diffuse) - Гідрологія/Метеорологія
    public double NaturalInflow { get; private set; }      
    public double NaturalEvaporation { get; private set; }
    
    // --- АГРЕГОВАНІ ПОТОКИ (Нові поля) ---
    public double TotalInput { get; private set; }
    public double TotalOutput { get; private set; }

    // --- РОЗРАХУНОК ---
    public double TheoreticalEndVolume { get; private set; }
    public double DiscrepancyDelta { get; private set; }
    public double DiscrepancyPercentage { get; private set; }
    public bool IsDisputed { get; private set; }
    
    private readonly List<BalanceIncludedReport> _includedReports = new();
    public IReadOnlyCollection<BalanceIncludedReport> IncludedReports => _includedReports.AsReadOnly();

#pragma warning disable CS8618
    private HydrologicalBalanceAct() : base()
    {
        
    }
#pragma warning restore CS8618

    private HydrologicalBalanceAct(
        HydrologicalBalanceActId id,
        MonitoringObjectId monitoringObjectId,
        DateTime periodStart,
        DateTime periodEnd,
        double actualVolumeStart,
        double actualVolumeEnd) : base(id)
    {
        MonitoringObjectId = monitoringObjectId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        ActualVolumeStart = actualVolumeStart;
        ActualVolumeEnd = actualVolumeEnd;
        CalculationDate = DateTime.UtcNow;
    }

    public static HydrologicalBalanceAct Initialize(
        MonitoringObjectId monitoringObjectId,
        DateTime periodStart,
        DateTime periodEnd,
        double actualVolumeStart,
        double actualVolumeEnd)
    {
        if (periodStart >= periodEnd) throw new Exception("Некоректний період.");
        if (actualVolumeStart < 0 || actualVolumeEnd < 0) throw new Exception("Об'єм не може бути від'ємним.");

        return new(HydrologicalBalanceActId.CreateUnique(), monitoringObjectId, periodStart, periodEnd, actualVolumeStart, actualVolumeEnd);
    }

    public void ConsolidateReports(IEnumerable<WaterUsageReport> reports)
    {
        TotalInput = 0;
        TotalOutput = 0;
        TotalIndustrialWithdrawal = 0;
        TotalIndustrialDischarge = 0;
        NaturalInflow = 0;
        NaturalEvaporation = 0;
        _includedReports.Clear();

        foreach (var report in reports)
        {
            if (report.ReportStatus != ReportStatus.Submitted && report.ReportStatus != ReportStatus.Verified)
                continue;

            _includedReports.Add(new BalanceIncludedReport(this.Id, report.Id));

            foreach (var record in report.Records)
            {
                if (record.RecordedFlowDirection == FlowDirection.Inflow)
                {
                    if (record.RecordedSourceType == SourceType.Point)
                    {
                        TotalIndustrialDischarge += record.Volume;
                    }
                    else if (record.RecordedSourceType == SourceType.Diffuse)
                    {
                        NaturalInflow += record.Volume;
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
                else if (record.RecordedFlowDirection == FlowDirection.Outflow)
                {
                    if (record.RecordedSourceType == SourceType.Point)
                    {
                        TotalIndustrialWithdrawal += record.Volume;
                    }
                    else if (record.RecordedSourceType == SourceType.Diffuse)
                    {
                        NaturalEvaporation += record.Volume;
                    }
                    else
                    {
                        throw new Exception();
                    }
                }
            }
        }
        
        Recalculate();
    }

    private void Recalculate()
    {
        // 1. Всього прийшло (Природне + Антропогенне)
        var totalIn = NaturalInflow + TotalIndustrialDischarge;
        TotalInput = totalIn;
        
        // 2. Всього пішло
        var totalOut = TotalIndustrialWithdrawal + NaturalEvaporation;
        TotalOutput = totalOut;

        // 3. Формула балансу
        TheoreticalEndVolume = ActualVolumeStart + totalIn - totalOut;

        // 4. Нев'язка (Факт - Теорія)
        DiscrepancyDelta = ActualVolumeEnd - TheoreticalEndVolume;

        // 5. Відсоток
        var turnover = totalIn + totalOut;
        DiscrepancyPercentage = turnover == 0 ? 0 : (Math.Abs(DiscrepancyDelta) / turnover) * 100;

        IsDisputed = DiscrepancyPercentage > 5.0;
        CalculationDate = DateTime.UtcNow;
    }
}