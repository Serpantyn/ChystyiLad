using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface ILikeRepository : IRepository<Like>
    {
        Task<Like?> GetLikeAsync(long userId, long? postId, long? commentId);
    }
}
