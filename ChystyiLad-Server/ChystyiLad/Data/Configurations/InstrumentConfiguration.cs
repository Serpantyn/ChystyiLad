using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class InstrumentConfiguration : IEntityTypeConfiguration<Instrument>
    {
        public void Configure(EntityTypeBuilder<Instrument> builder)
        {
            builder.HasMany(i => i.Tabs)
                   .WithOne(u => u.Instrument)
                   .HasForeignKey(u => u.InstrumentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(i => i.InstrumentName)
                   .IsRequired()
                   .HasMaxLength(20);
        }
    }
}
