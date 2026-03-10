using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class Message : BaseAuditableEntity
    {
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;
        public Guid ChatId { get; set; }
        public Chat Chat { get; set; } = null!;                                               

    }

}
