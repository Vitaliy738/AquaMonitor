using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class WaterManagementWorkConfigurations : IEntityTypeConfiguration<WaterManagementWork>
{
    public void Configure(EntityTypeBuilder<WaterManagementWork> builder)
    {
        ConfigureBase(builder);
        ConfigureProperties(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<WaterManagementWork> builder)
    {
        builder.ToTable("WaterManagementWorks");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => WaterManagementWorkId.Create(value));
    }

    private void ConfigureProperties(EntityTypeBuilder<WaterManagementWork> builder)
    {
        builder.Property(x => x.Code)
            .HasConversion(
                code => code.Value,
                value => WaterManagementWorkCode.Create(value).Value
            )
            .HasColumnName("Code")
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(x => x.FlowDirection)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.SourceType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
    }
}