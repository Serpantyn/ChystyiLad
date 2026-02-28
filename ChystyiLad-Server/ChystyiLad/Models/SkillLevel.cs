namespace ChystyiLad.Models
{
    public class SkillLevel : BaseEntity
    {
        public string SkillLevelName { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
