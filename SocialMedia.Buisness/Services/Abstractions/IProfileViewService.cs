using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.UserProfileDto;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IProfileViewService
    {
        Task<ResultDto<ProfileHeaderDto>> GetProfileHeaderAsync(string userId);
        Task<ResultDto<ProfileHeaderDto>> GetProfileHeaderByUsernameAsync(string username);
    }
}
