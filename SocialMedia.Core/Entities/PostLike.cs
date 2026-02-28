using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class PostLike : BaseAuditableEntity
    {
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public Guid PostId { get; set; }
        public Post Post { get; set; }
    }
}
