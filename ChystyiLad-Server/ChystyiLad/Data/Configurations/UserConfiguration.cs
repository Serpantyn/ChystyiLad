using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Username)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(u => u.Name)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(b => b.Bio)
                   .IsRequired(false)
                   .HasMaxLength(2000);

            builder.Property(s => s.SkillLevelId)
                   .HasDefaultValue(1);

            builder.Property(p => p.ProfilePicture)
                   .IsRequired(false);

            builder.Property(r => r.RegistrationDate)
                   .HasDefaultValueSql("CAST(GETDATE() AS date)");

            builder.Property(r => r.LastLogin)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
