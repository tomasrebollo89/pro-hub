using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProHub.Domain.Models;

namespace ProHub.Infrastructure.Persistence.Configurations;

public class ProfessionalSkillConfigurations : IEntityTypeConfiguration<ProfessionalSkill>
{
    public void Configure(EntityTypeBuilder<ProfessionalSkill> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ProfessionalId).IsRequired();
        builder.Property(e => e.Skill).HasConversion<string>().IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Since);

        builder.HasOne(e => e.Professional)
               .WithMany(p => p.Skills)
               .HasForeignKey(e => e.ProfessionalId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}