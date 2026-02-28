using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace ChystyiLad.Data.Repositories
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        public PostRepository(ChystyiLadContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Post>> GetAllPostsWithDetailsAsync()
        {
            return await _applicationContext.Posts
                .Include(c => c.User)
                .Include(c => c.Likes)
                .Include(c => c.Comments)
                .Include(c => c.Tab)
                .ToListAsync();
        }

        public async Task<Post?> GetPostWithDetailsAsync(long postId)
        {
            return await _applicationContext.Posts
                .Include(c => c.User)
                .Include(c => c.Likes)
                .Include(c => c.Comments)
                .Include(c => c.Tab)
                .FirstOrDefaultAsync(c => c.Id == postId);
        }
    }
}
