using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.Entity.ValueObject;
using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.Entity;

public class BalanceIncludedReport : Entity<BalanceIncludedReportId>
{
    public HydrologicalBalanceActId BalanceActId { get; private set; }
    
    public WaterUsageReportId ReportId { get; private set; }

#pragma warning disable CS8618
    private BalanceIncludedReport() : base()
    {
        
    }
#pragma warning restore CS8618

    internal BalanceIncludedReport(HydrologicalBalanceActId balanceId, WaterUsageReportId reportId) 
        : base(BalanceIncludedReportId.CreateUnique())
    {
        BalanceActId = balanceId;
        ReportId = reportId;
    }
}