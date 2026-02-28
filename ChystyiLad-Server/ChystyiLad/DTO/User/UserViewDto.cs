namespace ChystyiLad.DTO.User
{
    public class UserViewDto
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Bio { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public string SkillLevelName { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public int PostsCount { get; set; }
        public int TabsCount { get; set; }
    }
}
