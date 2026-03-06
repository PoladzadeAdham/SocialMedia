namespace SocialMedia.Buisness.Dtos.UserProfileDto
{
    public class ProfileHeaderDto
    {
        public string FullName { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? CoverImageUrl { get; set; }

        public int? PostsCount { get; set; }
        public int? FollowersCount { get; set; }
        public int? FollowingCount { get; set; }

        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? Username { get; set; }
        public bool IsFollowedByCurrentUser { get; set; }
        public string Id { get; set; }
    }
}
