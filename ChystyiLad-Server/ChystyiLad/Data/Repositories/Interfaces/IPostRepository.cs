using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface IPostRepository : IRepository<Post>
    {
        Task<Post> GetPostWithDetailsAsync(long postId);
        Task<IEnumerable<Post>> GetAllPostsWithDetailsAsync();
    }
}
