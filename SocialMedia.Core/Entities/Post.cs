using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class Post : BaseAuditableEntity
    {
        public string Content { get; set; }

        public string ImageUrl { get; set; }

        // Statistik məlumatlar
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int ShareCount { get; set; }

        // Foreign Key
        public string UserId { get; set; }
        public AppUser User { get; set; }

        // Navigation
        public ICollection<Comment> Comments { get; set; }
        public ICollection<PostLike> Likes { get; set; }

    }
}
