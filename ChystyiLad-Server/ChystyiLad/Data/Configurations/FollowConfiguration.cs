using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChystyiLad.Data.Configurations
{
    public class FollowConfiguration : IEntityTypeConfiguration<Follow>
    {
        public void Configure(EntityTypeBuilder<Follow> builder)
        {
            builder.HasOne(f => f.Follower)
                   .WithMany(u => u.Following)
                   .HasForeignKey(f => f.FollowerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.Following)
                   .WithMany(u => u.Followers) 
                   .HasForeignKey(f => f.FollowingId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
