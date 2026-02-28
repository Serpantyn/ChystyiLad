using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.DTO.Tab
{
    public class TabUpdateDto
    {
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        public string Content { get; set; }
        public bool IsPublic { get; set; }
        public long InstrumentId { get; set; }
        public long DifficultyLevelId { get; set; }
    }
}
