using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Core.Entities;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IUserProfileService
    {
        Task<ResultDto<UserProfileDto>> GetProfileAsync(string userId);

        Task<ResultDto> CreateProfileAsync(string userId, CreateUserProfileDto dto);

        Task<ResultDto> UpdateProfileAsync(string userId, UpdateUserProfileDto dto);

        Task<ResultDto> DeleteProfileAsync(string userId);
        Task<ResultDto> UpdateAccountSettingsAsync(string userId, UpdateAccountSettingsDto dto);
        Task<ResultDto> UpdateSocialMediaAsync(string userId, UpdateSocialMediaDto dto);
        Task<ResultDto<UpdateAccountSettingsDto>> GetAccountSettingsAsync(string userId);
        Task<ResultDto<UpdateSocialMediaDto>> GetSocialMediaAsync(string userId);
        Task<ResultDto<IEnumerable<ProfileHeaderDto>>> GetAllProfilesAsync(string currentUserId);

    }
}
