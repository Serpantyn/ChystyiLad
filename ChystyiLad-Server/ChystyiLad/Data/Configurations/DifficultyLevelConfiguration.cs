using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class DifficultyLevelConfiguration : IEntityTypeConfiguration<DifficultyLevel>
    {
        public void Configure(EntityTypeBuilder<DifficultyLevel> builder)
        {
            builder.HasMany(dl => dl.Tabs)
                   .WithOne(t => t.DifficultyLevel)
                   .HasForeignKey(t => t.DifficultyLevelId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(dl => dl.DifficultyLevelName)
                   .IsRequired()
                   .HasMaxLength(20);
        }
    }
}
