using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.Models;

namespace ChystyiLad.Data.Repositories
{
    public class InstrumentRepository : Repository<Instrument>, IInstrumentRepository
    {
        public InstrumentRepository(ChystyiLadContext context) : base(context)
        {
        }
    }
}
