namespace ChystyiLad.Models
{
    public class Like : BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public long UserId { get; set; }
        public User User { get; set; }
        public long? PostId { get; set; }
        public Post? Post { get; set; }
        public long? CommentId { get; set; }
        public Comment? Comment { get; set; }
    }
}
