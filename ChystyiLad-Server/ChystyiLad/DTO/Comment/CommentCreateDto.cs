namespace ChystyiLad.DTO.Comment
{
    public class CommentCreateDto
    {
        public string Content { get; set; }
        public long UserId { get; set; }
        public long PostId { get; set; }
    }
}
