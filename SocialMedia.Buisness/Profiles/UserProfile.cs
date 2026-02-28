using AutoMapper;
using SocialMedia.Buisness.Dtos.UserDto;
using SocialMedia.Core.Entities;

namespace SocialMedia.Buisness.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<AppUser, RegisterDto>().ReverseMap();
        }

    }
}
