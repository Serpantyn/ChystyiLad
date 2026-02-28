using ChystyiLad.Data;
using ChystyiLad.Models;

namespace ChystyiLad.Extensions
{
    public static class SeedingLocalExtensions
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ChystyiLadContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                try
                {
                    if (!db.Users.Any())
                    {
                        await SeedUsersAsync(db);
                        await SeedTabsAsync(db);
                        await SeedPostsAsync(db);
                        await SeedCommentsAsync(db);
                        await SeedLikesAsync(db);
                        await SeedFollowsAsync(db);

                        logger.LogInformation("Seeding completed successfully.");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred during seeding");
                }
            }
        }

        private static async Task SeedUsersAsync(ChystyiLadContext db)
        {
            db.Users.AddRange(
                new User
                {
                    Username = "john_guitarist",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test1234!"),
                    Name = "John Smith",
                    Email = "john@gmail.com",
                    Bio = "Guitar enthusiast and tab creator",
                    SkillLevelId = 3,
                    RegistrationDate = new DateOnly(2025, 1, 15),
                    LastLogin = new DateTime(2025, 12, 16, 18, 0, 0)
                },
                new User
                {
                    Username = "maria_bass",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test5678!"),
                    Name = "Maria Johnson",
                    Email = "maria@gmail.com",
                    Bio = "Bass player | music lover",
                    SkillLevelId = 2,
                    RegistrationDate = new DateOnly(2025, 3, 20),
                    LastLogin = new DateTime(2025, 12, 17, 9, 0, 0)
                }
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedTabsAsync(ChystyiLadContext db)
        {
            var user1 = db.Users.First(u => u.Username == "john_guitarist");
            var user2 = db.Users.First(u => u.Username == "maria_bass");

            db.Tabs.AddRange(
                new Tab
                {
                    Title = "Brooklyn Baby",
                    Description = "Lana Del Rey",
                    Content = "Tuning: Standard E\ne|-----2-----------------|-----------------------|\nB|----------67-----------|-----------------------|\nG|-67--------------------|-----------------------|\nD|--67-------------------|-----------------------|\nA|---------------67------|-----------------------|\nE|---5-------------------|-----------------------|",
                    CreatedAt = new DateTime(2025, 12, 16, 18, 16, 42),
                    UpdatedAt = new DateTime(2025, 12, 17, 9, 35, 53),
                    IsPublic = true,
                    UserId = user1.Id,
                    InstrumentId = 3,
                    DifficultyLevelId = 4
                },
                new Tab
                {
                    Title = "Acknowledge Me",
                    Description = "Doja Cat",
                    Content = "Tuning: Standard E\ne|-------67--------------|-----------------------|\nB|--67-------------------|-----------------------|\nG|-------------------67--|-----------------------|\nD|-----------67----------|-----------------------|\nA|-----------------------|-----------------------|\nE|-----------------------|-----------------------|",
                    CreatedAt = new DateTime(2025, 12, 17, 9, 29, 24),
                    UpdatedAt = new DateTime(2025, 12, 17, 9, 29, 24),
                    IsPublic = true,
                    UserId = user2.Id,
                    InstrumentId = 3,
                    DifficultyLevelId = 1
                }
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedPostsAsync(ChystyiLadContext db)
        {
            var user1 = db.Users.First(u => u.Username == "john_guitarist");
            var user2 = db.Users.First(u => u.Username == "maria_bass");
            var tab1 = db.Tabs.First(t => t.Title == "Brooklyn Baby");
            var tab2 = db.Tabs.First(t => t.Title == "Acknowledge Me");

            db.Posts.AddRange(
                new Post
                {
                    Title = "Check out my Brooklyn Baby tab!",
                    Content = "Just uploaded a new tab for Brooklyn Baby by Lana Del Rey. Hope you enjoy it!",
                    CreatedAt = new DateTime(2025, 12, 16, 18, 20, 0),
                    TabId = tab1.Id,
                    UserId = user1.Id
                },
                new Post
                {
                    Title = "Acknowledge Me - Doja Cat tab",
                    Content = "Finally figured out this one. Took me a while but here it is!",
                    CreatedAt = new DateTime(2025, 12, 17, 9, 35, 0),
                    TabId = tab2.Id,
                    UserId = user2.Id
                }
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedCommentsAsync(ChystyiLadContext db)
        {
            var user1 = db.Users.First(u => u.Username == "john_guitarist");
            var user2 = db.Users.First(u => u.Username == "maria_bass");
            var post1 = db.Posts.First(p => p.Title == "Check out my Brooklyn Baby tab!");
            var post2 = db.Posts.First(p => p.Title == "Acknowledge Me - Doja Cat tab");

            db.Comments.AddRange(
                new Comment
                {
                    Content = "Great tab! Very accurate.",
                    CreatedAt = new DateTime(2025, 12, 16, 19, 0, 0),
                    UserId = user2.Id,
                    PostId = post1.Id
                },
                new Comment
                {
                    Content = "Thanks for sharing this one!",
                    CreatedAt = new DateTime(2025, 12, 17, 10, 0, 0),
                    UserId = user1.Id,
                    PostId = post2.Id
                }
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedLikesAsync(ChystyiLadContext db)
        {
            var user1 = db.Users.First(u => u.Username == "john_guitarist");
            var user2 = db.Users.First(u => u.Username == "maria_bass");
            var post1 = db.Posts.First(p => p.Title == "Check out my Brooklyn Baby tab!");
            var post2 = db.Posts.First(p => p.Title == "Acknowledge Me - Doja Cat tab");
            var comment2 = db.Comments.First(c => c.Content == "Thanks for sharing this one!");

            db.Likes.AddRange(
                new Like
                {
                    UserId = user2.Id,
                    PostId = post1.Id,
                    CreatedAt = new DateTime(2025, 12, 16, 19, 5, 0)
                },
                new Like
                {
                    UserId = user1.Id,
                    PostId = post2.Id,
                    CreatedAt = new DateTime(2025, 12, 17, 10, 5, 0)
                },
                new Like
                {
                    UserId = user2.Id,
                    CommentId = comment2.Id,
                    CreatedAt = new DateTime(2025, 12, 17, 10, 10, 0)
                }
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedFollowsAsync(ChystyiLadContext db)
        {
            var user1 = db.Users.First(u => u.Username == "john_guitarist");
            var user2 = db.Users.First(u => u.Username == "maria_bass");

            db.Follows.AddRange(
                new Follow
                {
                    FollowerId = user1.Id,
                    FollowingId = user2.Id,
                    CreatedAt = new DateTime(2025, 12, 16, 18, 30, 0)
                },
                new Follow
                {
                    FollowerId = user2.Id,
                    FollowingId = user1.Id,
                    CreatedAt = new DateTime(2025, 12, 17, 9, 40, 0)
                }
            );

            await db.SaveChangesAsync();
        }
    }
}