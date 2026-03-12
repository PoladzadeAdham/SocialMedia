using SocialMedia.Buisness.Dtos.ChatViewModels;

namespace SocialMedia.Mvc.Model
{
    public class ChatIndexVM
    {
        public List<ChatGetVM> Chats { get; set; }
        public ChatGetVM SelectedChat { get; set; }
    }
}
