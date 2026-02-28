using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetUserWithDetailsAsync(long userId);
        Task<IEnumerable<User>> GetAllUsersWithDetailsAsync(); 
        Task<User> GetUserByUsernameAsync(string username);
    }
}
