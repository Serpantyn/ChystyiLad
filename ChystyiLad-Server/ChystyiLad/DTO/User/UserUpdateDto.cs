using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.DTO.User
{
    public class UserUpdateDto
    {
        public string Name { get; set; }
        public string? Bio { get; set; }
        public long SkillLevelId { get; set; }
    }
}
