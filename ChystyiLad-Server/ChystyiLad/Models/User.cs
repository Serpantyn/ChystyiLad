namespace ChystyiLad.Models
{
    public class User : BaseEntity
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public long SkillLevelId { get; set; }
        public SkillLevel SkillLevel { get; set; }
        public byte[]? ProfilePicture { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public DateTime LastLogin { get; set; }
        public ICollection<Tab> Tabs { get; set; } = new List<Tab>();
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<Follow> Following { get; set; } = new List<Follow>();
        public ICollection<Follow> Followers { get; set; } = new List<Follow>();
    }
}
