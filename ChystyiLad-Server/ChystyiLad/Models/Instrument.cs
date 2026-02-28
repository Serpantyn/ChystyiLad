namespace ChystyiLad.Models
{
    public class Instrument : BaseEntity
    {
        public string InstrumentName { get; set; }
        public ICollection<Tab> Tabs { get; set; } = new List<Tab>();
    }
}
