using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories
{
    public class DifficultyLevelRepository : Repository<DifficultyLevel>, IDifficultyLevelRepository
    {
        public DifficultyLevelRepository(ChystyiLadContext context) : base(context)
        {
        }
    }
}
