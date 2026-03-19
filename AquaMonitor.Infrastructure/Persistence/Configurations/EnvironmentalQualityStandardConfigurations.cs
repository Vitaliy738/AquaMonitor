using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class EnvironmentalQualityStandardConfigurations : IEntityTypeConfiguration<EnvironmentalQualityStandard>
{
    public void Configure(EntityTypeBuilder<EnvironmentalQualityStandard> builder)
    {
        ConfigureBase(builder);
        ConfigureSimpleProperties(builder);
        ConfigureValueObjects(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<EnvironmentalQualityStandard> builder)
    {
        builder.ToTable("EnvironmentalQualityStandards");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => EnvironmentalQualityStandardId.Create(value));
    }

    private void ConfigureSimpleProperties(EntityTypeBuilder<EnvironmentalQualityStandard> builder)
    {
        builder.Property(x => x.WaterMacroCategory)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.ValidFrom)
            .HasColumnType("date")
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.ValidTo)
            .HasColumnType("date")
            .IsRequired(false);
    }

    private void ConfigureValueObjects(EntityTypeBuilder<EnvironmentalQualityStandard> builder)
    {
        builder.Property(x => x.RegulatoryDocument)
            .HasConversion(
                doc => doc.Value,
                value => RegulatoryDocumentReference.Create(value).Value
            )
            .HasColumnName("RegulatoryDocument")
            .HasMaxLength(500)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.AnnualAverageLimit)
            .HasConversion(
                c => c.ValueMicrograms,
                v => Concentration.FromMicrograms(v).Value
            )
            .HasColumnName("AnnualAverage_Value")
            .IsRequired(false)
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.MaxAllowableConcentration)
            .HasConversion(
                c => c.ValueMicrograms,
                v => Concentration.FromMicrograms(v).Value
            )
            .HasColumnName("MAC_Value")
            .IsRequired(false)
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.PnecLimit)
            .HasConversion(
                c => c.ValueMicrograms,
                v => Concentration.FromMicrograms(v).Value
            )
            .HasColumnName("PNEC_Value")
            .IsRequired(false)
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.BiotaLimit)
            .HasConversion(
                c => c.ValueMicrograms,
                v => Concentration.FromMicrograms(v).Value
            )
            .HasColumnName("Biota_Value")
            .IsRequired(false)
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
    }

    private void ConfigureRelationships(EntityTypeBuilder<EnvironmentalQualityStandard> builder)
    {
        builder.Property(x => x.PollutantId)
            .HasConversion(
                id => id.Value, 
                value => PollutantId.Create(value)
            )
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasOne<Pollutant>()
            .WithMany()
            .HasForeignKey(x => x.PollutantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PollutantId, x.WaterMacroCategory, x.ValidFrom });
    }
}