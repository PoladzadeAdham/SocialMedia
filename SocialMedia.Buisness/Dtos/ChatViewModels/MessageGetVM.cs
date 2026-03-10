namespace SocialMedia.Buisness.Dtos.ChatViewModels
{
    public class MessageGetVM
    {
        public Guid Id { get; set; }
        public string AppUserFullName { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; }    
    }

}
