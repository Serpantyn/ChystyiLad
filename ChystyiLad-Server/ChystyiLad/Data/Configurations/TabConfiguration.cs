using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class TabConfiguration : IEntityTypeConfiguration<Tab>
    {
        public void Configure(EntityTypeBuilder<Tab> builder)
        {
            builder.HasOne(t => t.User)
                   .WithMany(u => u.Tabs)
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Instrument)
                   .WithMany(i => i.Tabs)
                   .HasForeignKey(t => t.InstrumentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.DifficultyLevel)
                   .WithMany(d => d.Tabs)
                   .HasForeignKey(t => t.DifficultyLevelId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(t => t.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(t => t.Description)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(t => t.Content)
                   .IsRequired();

            builder.Property(t => t.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
