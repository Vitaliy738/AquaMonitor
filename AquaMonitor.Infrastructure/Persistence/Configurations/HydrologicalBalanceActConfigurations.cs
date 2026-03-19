using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate;
using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.Entity.ValueObject;
using AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class HydrologicalBalanceActConfigurations : IEntityTypeConfiguration<HydrologicalBalanceAct>
{
    public void Configure(EntityTypeBuilder<HydrologicalBalanceAct> builder)
    {
        ConfigureBase(builder);
        ConfigureManualInputs(builder);
        ConfigureComputedValues(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<HydrologicalBalanceAct> builder)
    {
        builder.ToTable("HydrologicalBalanceActs");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(id => id.Value, v => HydrologicalBalanceActId.Create(v));
    }

    private void ConfigureManualInputs(EntityTypeBuilder<HydrologicalBalanceAct> builder)
    {
        builder.Property(x => x.MonitoringObjectId)
            .HasConversion(id => id.Value, v => MonitoringObjectId.Create(v))
            .IsRequired();

        builder.Property(x => x.PeriodStart).HasColumnType("date").IsRequired();
        builder.Property(x => x.PeriodEnd).HasColumnType("date").IsRequired();
        builder.Property(x => x.CalculationDate).IsRequired(); // Timestamp

        builder.Property(x => x.ActualVolumeStart).IsRequired();
        builder.Property(x => x.ActualVolumeEnd).IsRequired();
    }

    private void ConfigureComputedValues(EntityTypeBuilder<HydrologicalBalanceAct> builder)
    {
        builder.Property(x => x.TotalIndustrialWithdrawal).IsRequired();
        builder.Property(x => x.TotalIndustrialDischarge).IsRequired();
        builder.Property(x => x.NaturalInflow).IsRequired();
        builder.Property(x => x.NaturalEvaporation).IsRequired();

        builder.Property(x => x.TotalInput).IsRequired();
        builder.Property(x => x.TotalOutput).IsRequired();

        builder.Property(x => x.TheoreticalEndVolume).IsRequired();
        builder.Property(x => x.DiscrepancyDelta).IsRequired();
        builder.Property(x => x.DiscrepancyPercentage).IsRequired();
        builder.Property(x => x.IsDisputed).IsRequired();
    }

    private void ConfigureRelationships(EntityTypeBuilder<HydrologicalBalanceAct> builder)
    {
        builder.OwnsMany(x => x.IncludedReports, link =>
        {
            link.ToTable("HydrologicalBalance_IncludedReports");

            link.HasKey(x => x.Id);
            link.Property(x => x.Id)
                .ValueGeneratedNever()
                .HasConversion(
                    id => id.Value,
                    value => BalanceIncludedReportId.Create(value)
                );

            link.WithOwner().HasForeignKey("BalanceActId");

            link.Property(x => x.ReportId)
                .HasConversion(id => id.Value, v => WaterUsageReportId.Create(v))
                .IsRequired();

            link.HasOne<WaterUsageReport>()
                .WithMany()
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}