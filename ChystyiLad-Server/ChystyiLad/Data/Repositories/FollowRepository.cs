using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;

namespace ChystyiLad.Data.Repositories
{
    public class FollowRepository : Repository<Follow>, IFollowRepository
    {
        public FollowRepository(ChystyiLadContext context) : base(context)
        {
        }

        public async Task<Follow?> GetFollowAsync(long followerId, long followingId)
        {
            return await _applicationContext.Follows
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId);
        }
    }
}
