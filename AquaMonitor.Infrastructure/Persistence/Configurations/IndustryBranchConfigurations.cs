using AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class IndustryBranchConfigurations : IEntityTypeConfiguration<IndustryBranch>
{
    public void Configure(EntityTypeBuilder<IndustryBranch> builder)
    {
        builder.ToTable("IndustryBranch");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => IndustryBranchId.Create(value)
            );
        
        builder.Property(x => x.Code)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Code)
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired(false);
    }
}