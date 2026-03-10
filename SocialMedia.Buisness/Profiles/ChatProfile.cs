using AutoMapper;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using SocialMedia.Core.Entities;

namespace SocialMedia.Buisness.Profiles
{
    public class ChatProfile : Profile
    {
        public ChatProfile()
        {
            CreateMap<Chat, ChatGetVM>().ReverseMap();
        }

    }


}
