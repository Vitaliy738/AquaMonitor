using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity;
using AquaMonitor.Domain.Aggregates.WaterQualityProtocolAggregate.Entity.ValueObject;
using AquaMonitor.Domain.DictionaryEntity.Reports.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class WaterQualityProtocolConfigurations : IEntityTypeConfiguration<WaterQualityProtocol>
{
    public void Configure(EntityTypeBuilder<WaterQualityProtocol> builder)
    {
        ConfigureBase(builder);
        ConfigureProperties(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<WaterQualityProtocol> builder)
    {
        builder.ToTable("WaterQualityProtocols");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => WaterQualityProtocolId.Create(value));
    }

    private void ConfigureProperties(EntityTypeBuilder<WaterQualityProtocol> builder)
    {
        builder.Property(x => x.ProtocolNumber)
            .HasMaxLength(50)
            .IsRequired();
        
        builder.HasIndex(x => x.ProtocolNumber)
            .IsUnique();

        builder.Property(x => x.LaboratoryName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.SamplingDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.AnalysisDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
    }

    private void ConfigureRelationships(EntityTypeBuilder<WaterQualityProtocol> builder)
    {
        builder.Property(x => x.MonitoringObjectId)
            .HasConversion(id => id.Value, v => MonitoringObjectId.Create(v))
            .IsRequired();

        builder.HasOne<MonitoringObject>()
            .WithMany()
            .HasForeignKey(x => x.MonitoringObjectId)
            .OnDelete(DeleteBehavior.Restrict);

        var navigation = builder.Metadata.FindNavigation(nameof(WaterQualityProtocol.Results));
        navigation!.SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Results)
            .WithOne()
            .HasForeignKey(x => x.WaterQualityProtocolId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class QualityParameterResultConfigurations : IEntityTypeConfiguration<QualityParameterResult>
{
    public void Configure(EntityTypeBuilder<QualityParameterResult> builder)
    {
        builder.ToTable("QualityParameterResults");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => QualityParameterResultId.Create(value));

        builder.Property(x => x.MethodologyCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.IsBelowLimitOfQuantification)
            .IsRequired();

        builder.OwnsOne(x => x.Value, nav =>
        {
            nav.Property(c => c.ValueMicrograms)
                .HasColumnName("ConcentrationValue")
                .IsRequired();
        });

        builder.Property(x => x.PollutantId)
            .HasConversion(id => id.Value, v => PollutantId.Create(v))
            .IsRequired();

        builder.HasOne<Pollutant>()
            .WithMany()
            .HasForeignKey(x => x.PollutantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.WaterQualityProtocolId)
            .HasConversion(id => id.Value, v => WaterQualityProtocolId.Create(v));
    }
}