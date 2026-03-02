namespace SocialMedia.Buisness.Dtos.UserProfileDto
{
    public class UpdateAccountSettingsDto
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? AlternateEmail { get; set; }
        public List<string>? Languages { get; set; }

    }
}
