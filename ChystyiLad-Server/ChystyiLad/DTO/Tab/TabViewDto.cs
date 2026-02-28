namespace ChystyiLad.DTO.Tab
{
    public class TabViewDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPublic { get; set; }
        public string AuthorUsername { get; set; }
        public string InstrumentName { get; set; }
        public string DifficultyLevelName { get; set; }
    }
}
