using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit.ValueObject;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Entity.WaterUsageRecord.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class WaterUsageReportConfigurations : IEntityTypeConfiguration<WaterUsageReport>
{
    public void Configure(EntityTypeBuilder<WaterUsageReport> builder)
    {
        ConfigureBase(builder);
        ConfigureProperties(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<WaterUsageReport> builder)
    {
        builder.ToTable("WaterUsageReports");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => WaterUsageReportId.Create(value));
    }

    private void ConfigureProperties(EntityTypeBuilder<WaterUsageReport> builder)
    {
        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.ReportNumber)
            .HasMaxLength(50)
            .IsRequired();
        
        builder.HasIndex(x => x.ReportNumber)
            .IsUnique();

        builder.Property(x => x.SubmissionDate);
        
        builder.Property(x => x.ReportingPeriodStart)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.ReportingPeriodEnd)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.ReportStatus)
            .HasConversion<string>() 
            .HasMaxLength(20)
            .IsRequired();
    }

    private void ConfigureRelationships(EntityTypeBuilder<WaterUsageReport> builder)
    {
        builder.Property(x => x.MonitoringSubjectId)
            .HasConversion(id => id.Value, v => MonitoringSubjectId.Create(v))
            .IsRequired();

        builder.HasOne<MonitoringSubject>()
            .WithMany()
            .HasForeignKey(x => x.MonitoringSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        var navigation = builder.Metadata.FindNavigation(nameof(WaterUsageReport.Records));
        navigation.SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Records)
            .WithOne()
            .HasForeignKey(x => x.WaterUsageReportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class WaterUsageRecordConfigurations : IEntityTypeConfiguration<WaterUsageRecord>
{
    public void Configure(EntityTypeBuilder<WaterUsageRecord> builder)
    {
        builder.ToTable("WaterUsageRecords");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(id => id.Value, v => WaterUsageRecordId.Create(v));

        builder.Property(x => x.WaterUsageReportId)
            .HasConversion(id => id.Value, v => WaterUsageReportId.Create(v));

        builder.Property(x => x.MonitoringObjectId)
            .HasConversion(id => id.Value, v => MonitoringObjectId.Create(v))
            .IsRequired();

        builder.Property(x => x.WaterManagementWorkId)
            .HasConversion(id => id.Value, v => WaterManagementWorkId.Create(v))
            .IsRequired();

        builder.Property(x => x.PermitLimitId)
            .HasConversion(id => id.Value, v => PermitLimitId.Create(v))
            .IsRequired();

        builder.Property(x => x.Volume).IsRequired();

        builder.Property(x => x.RecordedFlowDirection)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.RecordedSourceType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
    }
}