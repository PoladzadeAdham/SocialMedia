using AutoMapper;
using SocialMedia.Buisness.Dtos.ChatViewModels;
using SocialMedia.Core.Entities;

namespace SocialMedia.Buisness.Profiles
{
    public class MessageProfile : Profile
    {
        public MessageProfile()
        {
            CreateMap<Message, MessageGetVM>().ForMember(x => x.AppUserFullName, x => x.MapFrom(x => x.AppUser.Fullname)).ReverseMap();

            CreateMap<Message, MessageCreateVm>().ReverseMap();

        }
    }

}
