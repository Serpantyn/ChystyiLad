using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;

namespace ChystyiLad.Data.Repositories
{
    public class LikeRepository : Repository<Like>, ILikeRepository
    {
        public LikeRepository(ChystyiLadContext context) : base(context)
        {
        }

        public async Task<Like?> GetLikeAsync(long userId, long? postId, long? commentId)
        {
            if (postId.HasValue)
            {
                return await _applicationContext.Likes
                    .FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);
            }
            if (commentId.HasValue)
            {
                return await _applicationContext.Likes
                    .FirstOrDefaultAsync(l => l.UserId == userId && l.CommentId == commentId);
            }
            return null;
        }
    }
}
