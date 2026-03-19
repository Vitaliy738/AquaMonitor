using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit.ValueObject;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class EcologicalPermitConfigurations : IEntityTypeConfiguration<EcologicalPermit>
{
    public void Configure(EntityTypeBuilder<EcologicalPermit> builder)
    {
        ConfigureBase(builder);
        ConfigureProperties(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<EcologicalPermit> builder)
    {
        builder.ToTable("EcologicalPermits");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => EcologicalPermitId.Create(value)); 
    }

    private void ConfigureProperties(EntityTypeBuilder<EcologicalPermit> builder)
    {
        builder.Property(x => x.PermitNumber)
            .HasConversion(
                number => number.Value,
                value => EcologicalPermitNumber.Create(value).Value
            )
            .HasColumnName("PermitNumber")
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            
        builder.HasIndex(x => x.PermitNumber)
            .IsUnique();

        builder.Property(x => x.IssuingAuthority)
            .HasMaxLength(200)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.IssueDate)
            .HasColumnType("date")
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.ExpirationDate)
            .HasColumnType("date")
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
    }

    private void ConfigureRelationships(EntityTypeBuilder<EcologicalPermit> builder)
    {
        builder.Property(x => x.MonitoringSubjectId)
            .HasConversion(
                id => id.Value,
                value => MonitoringSubjectId.Create(value))
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasOne<MonitoringSubject>()
            .WithMany()
            .HasForeignKey(x => x.MonitoringSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Limits)
            .WithOne()
            .HasForeignKey(x => x.EcologicalPermitId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata.FindNavigation(nameof(EcologicalPermit.Limits))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class PermitLimitConfigurations : IEntityTypeConfiguration<PermitLimit>
{
    public void Configure(EntityTypeBuilder<PermitLimit> builder)
    {
        builder.ToTable("PermitLimits");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value, 
                value => PermitLimitId.Create(value));

        builder.Property(x => x.VolumeLimit)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.WaterManagementWorkId)
            .HasConversion(id => id.Value, v => WaterManagementWorkId.Create(v))
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.MonitoringObjectId)
            .HasConversion(id => id.Value, value => MonitoringObjectId.Create(value))
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            
        builder.Property(x => x.EcologicalPermitId)
            .HasConversion(id => id.Value, v => EcologicalPermitId.Create(v))
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(x => new { x.EcologicalPermitId, x.WaterManagementWorkId, x.MonitoringObjectId })
            .IsUnique();
    }
}