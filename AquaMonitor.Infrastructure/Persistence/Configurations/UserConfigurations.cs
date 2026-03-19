using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.UserAggregate;
using AquaMonitor.Domain.Aggregates.UserAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaMonitor.Infrastructure.Persistence.Configurations;

public class UserConfigurations : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasConversion(
                id => id.Value, 
                value => UserId.Create(value));
        
        builder.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(e => e.LastName).HasMaxLength(50).IsRequired();

        builder.Property(e => e.Email)
            .HasConversion(
                email => email.Value,
                value => EmailAddress.LoadFromDb(value))
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(e => e.Email).IsUnique();

        builder.Property(e => e.PasswordHash)
            .HasColumnName("PasswordHash")
            .IsRequired();
        
    }
}