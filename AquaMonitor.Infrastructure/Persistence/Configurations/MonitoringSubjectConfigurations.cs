using AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class MonitoringSubjectConfigurations : IEntityTypeConfiguration<MonitoringSubject>
{
    public void Configure(EntityTypeBuilder<MonitoringSubject> builder)
    {
        ConfigureBase(builder);
        ConfigureSimpleProperties(builder);
        ConfigureValueObjects(builder);
        ConfigureRelationships(builder);
    }

    private void ConfigureBase(EntityTypeBuilder<MonitoringSubject> builder)
    {
        builder.ToTable("MonitoringSubjects");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value, 
                value => MonitoringSubjectId.Create(value));
    }

    private void ConfigureSimpleProperties(EntityTypeBuilder<MonitoringSubject> builder)
    {
        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Address)
            .HasMaxLength(500)
            .IsRequired();
    }

    private void ConfigureValueObjects(EntityTypeBuilder<MonitoringSubject> builder)
    {
        builder.Property(x => x.EdrpouCode)
            .HasConversion(
                code => code.Value,
                value => EdrpouCode.Create(value).Value
            )
            .HasColumnName("EdrpouCode")
            .HasMaxLength(10)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

        builder.HasIndex(x => x.EdrpouCode)
            .IsUnique();
        
        builder.Property(x => x.ContactEmail)
            .HasConversion(
                email => email.Value,
                value => EmailAddress.Create(value).Value
            )
            .HasColumnName("ContactEmail")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.KatottgCode)
            .HasConversion(
                code => code.Value,
                value => KatottgCode.Create(value).Value
            )
            .HasColumnName("KatottgCode")
            .HasMaxLength(20)
            .IsRequired();
    }

    private void ConfigureRelationships(EntityTypeBuilder<MonitoringSubject> builder)
    {
        builder.Property(x => x.IndustryBranchId)
            .HasConversion(
                id => id.Value,
                value => IndustryBranchId.Create(value))
            .IsRequired();

        builder.HasOne<IndustryBranch>()
            .WithMany()
            .HasForeignKey(x => x.IndustryBranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}