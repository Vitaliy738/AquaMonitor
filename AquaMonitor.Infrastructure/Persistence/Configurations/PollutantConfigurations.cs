using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class PollutantConfigurations : IEntityTypeConfiguration<Pollutant>
{
    public void Configure(EntityTypeBuilder<Pollutant> builder)
    {
        ConfigureBase(builder);
        ConfigureProperties(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<Pollutant> builder)
    {
        builder.ToTable("Pollutants");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => PollutantId.Create(value));
    }

    private void ConfigureProperties(EntityTypeBuilder<Pollutant> builder)
    {
        builder.Property(x => x.StateCode)
            .HasConversion(
                code => code.Value,
                value => StatePollutantCode.Create(value).Value
            )
            .HasColumnName("StateCode")
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);        
        
        builder.HasIndex(x => x.StateCode)
            .IsUnique();
        
        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();
        
        builder.HasIndex(x => x.Name)
            .IsUnique();
        
        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(x => x.CasNumber)
            .HasConversion(
                code => code.Value,
                value => CasNumber.Create(value).Value
            )
            .HasColumnName("CasNumber")
            .HasMaxLength(20)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(x => x.CasNumber)
            .IsUnique();

        builder.Property(x => x.EuNumber)
            .HasConversion(
                code => code.Value,
                value => EuNumber.Create(value).Value
            )
            .HasColumnName("EuNumber")
            .HasMaxLength(20)
            .IsRequired(false)
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(x => x.EuNumber)
            .IsUnique();

        builder.Property(x => x.IsPriorityHazardous)
            .IsRequired();
    }
}