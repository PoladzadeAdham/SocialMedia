using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class Comment : BaseAuditableEntity
    {
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relations
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public Guid PostId { get; set; }
        public Post Post { get; set; }

    }
}
