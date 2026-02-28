namespace ChystyiLad.Models
{
    public class Comment : BaseEntity
    {
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public long UserId { get; set; }
        public User User { get; set; }
        public long PostId { get; set; }
        public Post Post { get; set; }
        public ICollection<Like> Likes { get; set; } = new List<Like>();
    }
}
