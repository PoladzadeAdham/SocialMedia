using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class AppUserChat : BaseAuditableEntity
    {
        public Guid ChatId { get; set; }
        public Chat Chat { get; set; } = null!;
        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;
        public bool IsAdmin { get; set; } = false;
    }

}
