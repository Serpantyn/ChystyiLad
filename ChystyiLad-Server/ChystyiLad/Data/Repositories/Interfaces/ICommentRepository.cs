using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface ICommentRepository : IRepository<Comment>
    {
        Task<IEnumerable<Comment>> GetCommentsForPostAsync(long postId);
        Task<Comment> GetCommentWithDetailsAsync(long commentId);
    }
}
