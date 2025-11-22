
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProHub.Domain.Models;

namespace ProHub.Infrastructure.Persistence.Configurations;

public class UserConfigurations : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(100);
        builder.Property(e => e.PasswordHash).IsRequired();
        builder.Property(e => e.AuthProvider).HasConversion<string>().IsRequired();
        builder.Property(e => e.Type).HasConversion<string>().IsRequired();
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Country).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Province).IsRequired().HasMaxLength(100);
        builder.Property(e => e.City).IsRequired().HasMaxLength(100);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(e => e.UpdatedAt).IsRequired(false);

        builder.HasOne(u => u.ProfessionalProfile) 
               .WithOne(p => p.User)
               .HasForeignKey<Professional>(p => p.Id)
               .IsRequired(false);
    }
}