namespace ChystyiLad.Models
{
    public class Tab : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Content { get; set; } 
        public DateTime CreatedAt { get; set; } 
        public DateTime UpdatedAt { get; set; }
        public bool IsPublic { get; set; }
        public long UserId { get; set; }
        public User User { get; set; }
        public long InstrumentId { get; set; }
        public Instrument Instrument { get; set; }
        public long DifficultyLevelId { get; set; }
        public DifficultyLevel DifficultyLevel { get; set; }
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}
