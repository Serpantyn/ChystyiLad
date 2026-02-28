using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories
{
    public class SkillLevelRepository : Repository<SkillLevel>, ISkillLevelRepository
    {
        public SkillLevelRepository(ChystyiLadContext context) : base(context)
        {
        }
    }
}
