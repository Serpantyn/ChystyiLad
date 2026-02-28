using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface IFollowRepository : IRepository<Follow>
    {
        Task<Follow> GetFollowAsync(long followerId, long followingId);
    }
}
