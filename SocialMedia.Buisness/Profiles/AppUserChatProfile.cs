using AutoMapper;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using SocialMedia.Core.Entities;

namespace SocialMedia.Buisness.Profiles
{
    public class AppUserChatProfile : Profile
    {
        public AppUserChatProfile()
        {
            CreateMap<AppUserChat, AppUserChatGetVM>()
                .ForMember(x => x.AppUserFullName, x => x.MapFrom(x => x.AppUser.Fullname)).ReverseMap();
                        
        }

    }


}
