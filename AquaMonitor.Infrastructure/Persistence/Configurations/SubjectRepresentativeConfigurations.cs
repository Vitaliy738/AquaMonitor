using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class SubjectRepresentativeConfigurations : IEntityTypeConfiguration<SubjectRepresentative>
{
    public void Configure(EntityTypeBuilder<SubjectRepresentative> builder)
    {
        builder.ToTable("SubjectRepresentatives");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,
                value => SubjectRepresentativeId.Create(value));

        builder.Property(x => x.UserId)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.MonitoringSubjectId)
            .HasConversion(
                id => id.Value,
                value => MonitoringSubjectId.Create(value))
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.MonitoringSubjectId })
            .IsUnique();

        builder.HasOne<MonitoringSubject>()
            .WithMany()
            .HasForeignKey(x => x.MonitoringSubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}