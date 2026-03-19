using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.RiverBasinAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class MonitoringObjectConfigurations : IEntityTypeConfiguration<MonitoringObject>
{
    public void Configure(EntityTypeBuilder<MonitoringObject> builder)
    {
        ConfigureBase(builder);
        ConfigureSimpleProperties(builder);
        ConfigureValueObjects(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<MonitoringObject> builder)
    {
        builder.ToTable("MonitoringObjects");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value, 
                value => MonitoringObjectId.Create(value));
    }

    private void ConfigureSimpleProperties(EntityTypeBuilder<MonitoringObject> builder)
    {
        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();
            
        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired(false);
        
        builder.Property(x => x.StationCode)
            .HasMaxLength(50)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
        
        builder.HasIndex(x => x.StationCode)
            .IsUnique();
        
        builder.Property(x => x.WaterObjectType)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
        
        builder.Property(x => x.IsHeavilyModifiedOrArtificial)
            .IsRequired();
    }

    private void ConfigureValueObjects(EntityTypeBuilder<MonitoringObject> builder)
    {
        builder.Property(x => x.KatottgCode)
            .HasConversion(
                code => code.Value,
                value => KatottgCode.Create(value).Value
            )
            .HasColumnName("KatottgCode")
            .HasMaxLength(20)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
        
        builder.HasIndex(x => x.KatottgCode);

        builder.Property(x => x.SurfaceArea)
            .HasConversion(
                v => v.ValueSquareKm,
                v => SurfaceArea.FromSquareKilometers(v).Value
            )
            .HasColumnName("SurfaceAreaKm2")
            .IsRequired();

        builder.OwnsOne(x => x.Location, nav =>
        {
            nav.Property(p => p.Latitude)
                .HasColumnName("Latitude")
                .IsRequired()
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            
            nav.Property(p => p.Longitude)
                .HasColumnName("Longitude")
                .IsRequired()
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            
            nav.HasIndex(p => new { p.Latitude, p.Longitude });
        });
    }

    private void ConfigureRelationships(EntityTypeBuilder<MonitoringObject> builder)
    {
        builder.Property(x => x.RiverBasinId)
            .HasConversion(
                id => id.Value, 
                value => RiverBasinId.Create(value))
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasOne<RiverBasin>()
            .WithMany()
            .HasForeignKey(x => x.RiverBasinId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}