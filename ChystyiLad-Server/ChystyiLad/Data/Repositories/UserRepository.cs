using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace ChystyiLad.Data.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ChystyiLadContext context) : base(context)
        {
        }

        public async Task<IEnumerable<User>> GetAllUsersWithDetailsAsync()
        {
            return await _applicationContext.Users
                .Include(u => u.SkillLevel)
                .Include(f => f.Followers)
                .Include(f => f.Following)
                .Include(t => t.Tabs)
                .Include(p => p.Posts)
                .ToListAsync();
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _applicationContext.Users
                .Include(u => u.SkillLevel)
                .Include(f => f.Followers)
                .Include(f => f.Following)
                .Include(t => t.Tabs)
                .Include(p => p.Posts)
                .FirstOrDefaultAsync(c => c.Username == username);
        }

        public async Task<User?> GetUserWithDetailsAsync(long userId)
        {
            return await _applicationContext.Users
                .Include(u => u.SkillLevel)
                .Include(f => f.Followers)
                .Include(f => f.Following)
                .Include(t => t.Tabs)
                .Include(p => p.Posts)
                .FirstOrDefaultAsync(c => c.Id == userId);
        }
    }
}
