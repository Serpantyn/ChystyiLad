using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.DTO.User
{
    public class UserCreateDto
    {
        [Required]
        public string Username { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? Bio { get; set; }
        public long SkillLevelId { get; set; }
    }
}
