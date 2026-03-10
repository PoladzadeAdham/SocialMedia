using SocialMedia.Core.Common;

namespace SocialMedia.Core.Entities
{
    public class Chat : BaseAuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public ICollection<AppUserChat> AppUserChats { get; set; } = [];
        public ICollection<Message> Messages { get; set; } = [];
    }

}
