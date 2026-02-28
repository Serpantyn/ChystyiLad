namespace ChystyiLad.Models
{
    public class DifficultyLevel : BaseEntity
    {
        public string DifficultyLevelName { get; set; }
        public ICollection<Tab> Tabs { get; set; } = new List<Tab>();
    }
}
