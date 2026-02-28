using ChystyiLad.Data.Configurations;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;

namespace ChystyiLad.Data
{
    public class ChystyiLadContext : DbContext
    {
        public ChystyiLadContext(DbContextOptions<ChystyiLadContext> options)
            : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Tab> Tabs { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<SkillLevel> SkillLevels { get; set; }
        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<DifficultyLevel> DifficultyLevels { get; set; }
        public DbSet<Follow> Follows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new DifficultyLevelConfiguration());
            modelBuilder.ApplyConfiguration(new InstrumentConfiguration());
            modelBuilder.ApplyConfiguration(new SkillLevelConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new TabConfiguration());
            modelBuilder.ApplyConfiguration(new PostConfiguration());
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
            modelBuilder.ApplyConfiguration(new LikeConfiguration());
            modelBuilder.ApplyConfiguration(new FollowConfiguration());
        }
    }
}
