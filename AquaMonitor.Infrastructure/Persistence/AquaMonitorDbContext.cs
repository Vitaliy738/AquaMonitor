using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;
using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate;
using AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using AquaMonitor.Domain.Aggregates.RiverBasinAggregate;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate;
using AquaMonitor.Domain.Aggregates.UserAggregate;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Infrastructure.Persistence;

public class AquaMonitorDbContext : DbContext, IApplicationDbContext
{
    public AquaMonitorDbContext(DbContextOptions<AquaMonitorDbContext> options) 
        : base(options) { }

    // --- 1. АДМІНІСТРАТИВНА ЧАСТИНА ---
    public DbSet<User> Users => Set<User>();
    public DbSet<SubjectRepresentative> SubjectRepresentatives => Set<SubjectRepresentative>();

    // --- 2. ДОВІДНИКИ ---
    public DbSet<MonitoringSubject> MonitoringSubjects => Set<MonitoringSubject>();
    public DbSet<WaterManagementWork> WaterManagementWorks => Set<WaterManagementWork>();
    public DbSet<Pollutant> Pollutants => Set<Pollutant>();
    public DbSet<RiverBasin> RiverBasins => Set<RiverBasin>();
    public DbSet<MonitoringObject> MonitoringObjects => Set<MonitoringObject>();

    public DbSet<IndustryBranch> IndustryBranches => Set<IndustryBranch>();

    public DbSet<EnvironmentalQualityStandard> EnvironmentalQualityStandards => Set<EnvironmentalQualityStandard>();

    // --- 3. ДОКУМЕНТИ (Агрегати) ---
    public DbSet<EcologicalPermit> EcologicalPermits => Set<EcologicalPermit>();
    public DbSet<PermitLimit> PermitLimits => Set<PermitLimit>();
    public DbSet<WaterUsageReport> WaterUsageReports => Set<WaterUsageReport>();
    public DbSet<WaterQualityProtocol> WaterQualityProtocols => Set<WaterQualityProtocol>();
    
    // --- 4. АНАЛІТИКА ---
    public DbSet<HydrologicalBalanceAct> HydrologicalBalanceActs => Set<HydrologicalBalanceAct>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AquaMonitorDbContext).Assembly);
    }
}