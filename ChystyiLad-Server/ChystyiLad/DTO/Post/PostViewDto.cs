namespace ChystyiLad.DTO.Post
{
    public class PostViewDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime Created { get; set; } 
        public string AuthorUsername { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public long? LinkedTabId { get; set; }
        public string? LinkedTabName { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
    }
}