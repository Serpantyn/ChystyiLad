using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;

namespace ChystyiLad.Data.Repositories
{
    public class CommentRepository : Repository<Comment>, ICommentRepository
    {
        public CommentRepository(ChystyiLadContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Comment>> GetCommentsForPostAsync(long postId)
        {
            return await _applicationContext.Comments
                .Where(c => c.PostId == postId)
                .Include(c => c.User)
                .Include(c => c.Likes)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comment?> GetCommentWithDetailsAsync(long commentId)
        {
            return await _applicationContext.Comments
                .Include(c => c.User)
                .Include(c => c.Likes)
                .FirstOrDefaultAsync(c => c.Id == commentId);
        }
    }
}
