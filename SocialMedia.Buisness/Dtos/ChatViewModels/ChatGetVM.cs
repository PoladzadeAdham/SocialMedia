namespace SocialMedia.Buisness.Dtos.ChatViewModels
{
    public class ChatGetVM
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public ICollection<AppUserChatGetVM> AppUserChats { get; set; } = [];
        public ICollection<MessageGetVM> Messages { get; set; } = [];

    }
}
