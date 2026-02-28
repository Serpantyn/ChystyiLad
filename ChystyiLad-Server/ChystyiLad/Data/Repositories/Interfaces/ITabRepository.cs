using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories.Interfaces
{
    public interface ITabRepository : IRepository<Tab>
    {
        Task<Tab> GetTabWithDetailsAsync(long tabId);
        Task<IEnumerable<Tab>> GetAllTabsForUserAsync(long userId);
    }
}
