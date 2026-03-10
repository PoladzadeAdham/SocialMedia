using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;

namespace SocialMedia.Core.Entities
{
    public class AppUser : IdentityUser
    {
        // Profile məlumatları
        public string Fullname { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiredDate { get; set; }

        // 1-1 relation
        public UserProfile Profile { get; set; }

        // Relations
        public ICollection<Post> Posts { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public ICollection<PostLike> PostLike { get; set; }
        public ICollection<Follow> Followers { get; set; }
        public ICollection<Follow> Following { get; set; }
        //public ICollection<GroupMember> GroupMemberships { get; set; }
        public ICollection<AppUserChat> AppUserChats { get; set; } = [];
        public ICollection<Message> Messages { get; set; } = [];

    }
}
