using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class SkillLevelConfiguration : IEntityTypeConfiguration<SkillLevel>
    {
        public void Configure(EntityTypeBuilder<SkillLevel> builder)
        {
            builder.HasMany(sl => sl.Users)
                   .WithOne(u => u.SkillLevel)
                   .HasForeignKey(u => u.SkillLevelId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(sl => sl.SkillLevelName)
                   .IsRequired()
                   .HasMaxLength(20);
        }
    }
}
