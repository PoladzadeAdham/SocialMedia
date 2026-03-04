using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class UserProfile : BaseAuditableEntity
    {

        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }

        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? MaritalStatus { get; set; }

        public string? Address { get; set; }

        public string? ProfileImageUrl { get; set; }
        public string? CoverImageUrl { get; set; }
        // Foreign Key
        public string? UserId { get; set; }

        public AppUser User { get; set; }

        // ===== Account Settings =====
        public string? AlternateEmail { get; set; }

        // JSON olaraq saxlanacaq
        public List<string>? Languages { get; set; } = new();

        // ===== Social Media =====
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? YouTubeUrl { get; set; }

    }
}
