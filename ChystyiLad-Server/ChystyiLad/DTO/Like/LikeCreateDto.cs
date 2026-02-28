using ChystyiLad.DTO.Validation;

namespace ChystyiLad.DTO.Like
{
    [LikeTargetAttribute]
    public class LikeCreateDto
    {
        public long UserId { get; set; }
        public long? PostId { get; set; }
        public long? CommentId { get; set; }
    }
}
