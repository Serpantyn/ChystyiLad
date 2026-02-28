using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace ChystyiLad.Data.Repositories
{
    public class TabRepository : Repository<Tab>, ITabRepository
    {
        public TabRepository(ChystyiLadContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Tab>> GetAllTabsForUserAsync(long userId)
        {
            return await _applicationContext.Tabs
                .Where(t => t.UserId == userId)
                .Include(c => c.User)
                .Include(c => c.Instrument)
                .Include(c => c.DifficultyLevel)
                .ToListAsync();
        }

        public async Task<Tab?> GetTabWithDetailsAsync(long tabId)
        {
            return await _applicationContext.Tabs
                .Include(c => c.User)
                .Include(c => c.Instrument)
                .Include(c => c.DifficultyLevel)
                .FirstOrDefaultAsync(c => c.Id == tabId);
        }
    }
}
