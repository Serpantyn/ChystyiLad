namespace ChystyiLad.Models
{
    public class Follow : BaseEntity
    {
        public DateTime CreatedAt { get; set; }
        public long FollowerId { get; set; }
        public User Follower { get; set; }
        public long FollowingId { get; set; }
        public User Following { get; set; }
    }
}
