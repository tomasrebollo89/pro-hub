using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProHub.Domain.Models;

namespace ProHub.Infrastructure.Persistence.Configurations;

public class ProfessionalConfigurations : IEntityTypeConfiguration<Professional>
{
    public void Configure(EntityTypeBuilder<Professional> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasOne(p => p.User)
               .WithOne()
               .HasForeignKey<Professional>(p => p.Id);
        builder.Property(p => p.AboutMe)
               .HasMaxLength(500);
        builder.Property(p => p.InstagramUrl)
               .HasMaxLength(200);
        builder.Property(p => p.FacebookUrl)
               .HasMaxLength(200);
        builder.Property(p => p.TikTokUrl)
               .HasMaxLength(200);
        builder.HasMany(p => p.Skills)
               .WithOne(s => s.Professional);
    }
}