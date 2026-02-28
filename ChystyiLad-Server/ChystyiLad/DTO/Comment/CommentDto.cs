using ChystyiLad.Models;

namespace ChystyiLad.DTO.Comment
{
    public class CommentDto
    {
        public long Id { get; set; }
        public string Content { get; set; }
        public string AuthorUsername { get; set; }
        public long PostId { get; set; }
        public int LikeCount { get; set; }
    }
}
