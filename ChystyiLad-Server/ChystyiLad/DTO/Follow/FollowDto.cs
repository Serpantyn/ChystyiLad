using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.DTO.Follow
{
    public class FollowDto
    {
        [Required]
        public long FollowerId { get; set; }
        [Required]
        public long FollowingId { get; set; }
    }
}
