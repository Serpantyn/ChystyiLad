using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.HasOne(p => p.User)
                   .WithMany(u => u.Posts)
                   .HasForeignKey(p => p.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Tab)
                   .WithMany(t => t.Posts)
                   .HasForeignKey(p => p.TabId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(p => p.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.Content)
                   .IsRequired()
                   .HasMaxLength(5000);

            builder.Property(p => p.CreatedAt)
                  .HasDefaultValueSql("GETDATE()");
        }
    }
}
