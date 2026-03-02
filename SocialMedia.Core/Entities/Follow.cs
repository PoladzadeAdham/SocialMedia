using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class Follow : BaseAuditableEntity
    {
        public string FollowerId { get; set; }
        public AppUser Follower { get; set; }
        public string FollowingId { get; set; }
        public AppUser Following { get; set; }          

    }
}
