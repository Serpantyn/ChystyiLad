using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.DTO.Post
{
    public class PostCreateDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Content { get; set; }
        public long UserId { get; set; }
        public long? TabId { get; set; }
    }
}
