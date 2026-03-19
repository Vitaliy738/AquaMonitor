using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;
using AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using AquaMonitor.Domain.Aggregates.RiverBasinAggregate;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.Common.Interfaces.Persistence;

public interface IApplicationDbContext
{
    DbSet<RiverBasin> RiverBasins { get; }
    DbSet<MonitoringObject> MonitoringObjects { get; }
    DbSet<IndustryBranch> IndustryBranches { get; }
    DbSet<MonitoringSubject> MonitoringSubjects { get; }
    DbSet<Pollutant> Pollutants { get; }
    DbSet<WaterManagementWork> WaterManagementWorks { get; }
    DbSet<EcologicalPermit> EcologicalPermits { get; }
    DbSet<PermitLimit> PermitLimits { get; }
    DbSet<EnvironmentalQualityStandard> EnvironmentalQualityStandards { get; }
    DbSet<SubjectRepresentative> SubjectRepresentatives { get; }
    DbSet<WaterUsageReport> WaterUsageReports { get; }
    DbSet<WaterQualityProtocol> WaterQualityProtocols { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}