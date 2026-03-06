using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Buisness.Exceptions;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions;
using SocialMedia.DataAccess.Repositories.Implementations;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class UserProfileService(IUserProfileRepository _userProfileRepository, ICloudinaryService _cloudinaryService, UserManager<AppUser> _userManager, IFollowRepository _followRepository) : IUserProfileService
    {
        public async Task<ResultDto<UpdateAccountSettingsDto>> GetAccountSettingsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            var profile = await _userProfileRepository.GetByUserId(userId);
            if (profile == null)
                throw new NotFoundException("Profile not found");

            UpdateAccountSettingsDto accountSettings = new UpdateAccountSettingsDto()
            {
                UserName = user.UserName,
                Languages = profile.Languages,
                Email = user.Email,
                AlternateEmail = profile.AlternateEmail
            };

            return new ResultDto<UpdateAccountSettingsDto>(accountSettings);

        }



        public async Task<ResultDto> UpdateAccountSettingsAsync(string userId, UpdateAccountSettingsDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            var profile = await _userProfileRepository.GetByUserId(userId);
            if (profile == null)
                throw new NotFoundException("Profile not found");

            if (!string.IsNullOrWhiteSpace(dto.UserName))
                user.UserName = dto.UserName;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            await _userManager.UpdateAsync(user);

            // UserProfile update
            if (!string.IsNullOrWhiteSpace(dto.AlternateEmail))
                profile.AlternateEmail = dto.AlternateEmail;

            if (dto.Languages is not null)
                profile.Languages = dto.Languages;

            _userProfileRepository.Update(profile);
            await _userProfileRepository.SaveChangeAsync();

            return new ResultDto("Account settings updated successfully", 200, true);

        }

        public async Task<ResultDto> UpdateSocialMediaAsync(string userId, UpdateSocialMediaDto dto)
        {
            var profile = await _userProfileRepository.GetByUserId(userId);
            if (profile == null)
                throw new NotFoundException("Profile not found");

            if (!string.IsNullOrWhiteSpace(dto.FacebookUrl))
                profile.FacebookUrl = dto.FacebookUrl;

            if (!string.IsNullOrWhiteSpace(dto.TwitterUrl))
                profile.TwitterUrl = dto.TwitterUrl;

            if (!string.IsNullOrWhiteSpace(dto.InstagramUrl))
                profile.InstagramUrl = dto.InstagramUrl;

            if (!string.IsNullOrWhiteSpace(dto.YouTubeUrl))
                profile.YouTubeUrl = dto.YouTubeUrl;

            _userProfileRepository.Update(profile);
            await _userProfileRepository.SaveChangeAsync();

            return new ResultDto("Social media links updated successfully", 200, true);
        }

        public async Task<ResultDto<UpdateSocialMediaDto>> GetSocialMediaAsync(string userId)
        {
            var profile = await _userProfileRepository.GetByUserId(userId);

            if (profile == null)
                throw new NotFoundException("Profile not found");

            UpdateSocialMediaDto updateSocialMediaDto = new UpdateSocialMediaDto()
            {
                FacebookUrl = profile.FacebookUrl,
                TwitterUrl = profile.TwitterUrl,
                InstagramUrl = profile.InstagramUrl,
                YouTubeUrl = profile.YouTubeUrl,
            };

            return new ResultDto<UpdateSocialMediaDto>(updateSocialMediaDto);

        }


        public async Task<ResultDto> CreateProfileAsync(string userId, CreateUserProfileDto dto)
        {
            var exists = await _userProfileRepository.ExistsAsync(userId);

            if (exists)
                throw new AlreadyExistException("User has already profile");

            var profile = new UserProfile
            {
                UserId = userId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                City = dto.City,
                State = dto.State,
                Country = dto.Country,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                MaritalStatus = dto.MaritalStatus,
                Address = dto.Address,
            };

            if (dto.ProfileImage is { })
            {
                var imagePath = await _cloudinaryService.FileUploadAsync(dto.ProfileImage);
                profile.ProfileImageUrl = imagePath;
            }

            if (dto.CoverImage is { })
            {
                var imagePath = await _cloudinaryService.FileUploadAsync(dto.CoverImage);
                profile.CoverImageUrl = imagePath;
            }


            await _userProfileRepository.AddAsync(profile);
            await _userProfileRepository.SaveChangeAsync();

            return new ResultDto("Profile created successfully", 201, true);
        }

        public async Task<ResultDto> DeleteProfileAsync(string userId)
        {
            var profile = await _userProfileRepository.GetByUserId(userId);

            if (profile == null)
                throw new NotFoundException("Profile not found");

            _userProfileRepository.Delete(profile);
            await _userProfileRepository.SaveChangeAsync();

            return new ResultDto("Profile deleted successfully", 200, true);
        }

        public async Task<ResultDto<UserProfileDto>> GetProfileAsync(string userId)
        {
            var profile = await _userProfileRepository.GetByUserId(userId);

            if (profile == null)
                throw new NotFoundException();

            var dto = new UserProfileDto
            {
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                City = profile.City,
                State = profile.State,
                Country = profile.Country,
                Gender = profile.Gender,
                DateOfBirth = profile.DateOfBirth,
                MaritalStatus = profile.MaritalStatus,
                Address = profile.Address,
                ProfileImageUrl = profile.ProfileImageUrl,
                CoverImageUrl = profile.CoverImageUrl
            };

            return new ResultDto<UserProfileDto>
            {
                Data = dto,
                StatusCode = 200,
                IsSucced = true,
            };

        }


        public async Task<ResultDto<IEnumerable<ProfileHeaderDto>>> GetAllProfilesAsync(string currentUserId)
        {
            // 1️⃣ Bütün profilləri gətiririk
            var profiles = await _userProfileRepository.GetAll().ToListAsync();

            if (profiles == null || !profiles.Any())
                return new ResultDto<IEnumerable<ProfileHeaderDto>>
                {
                    Data = Enumerable.Empty<ProfileHeaderDto>(),
                    StatusCode = 404,
                    IsSucced = false,
                    Message = "Heç bir profil tapılmadı"
                };

            // 2️⃣ ProfileHeaderDto-ya map edirik
            var profileHeaders = new List<ProfileHeaderDto>();

            foreach (var profile in profiles)
            {
                var user = await _userManager.FindByIdAsync(profile.UserId);

                if (user != null)
                {
                    // Cari istifadəçi bu useri izləyirmi?
                    bool isFollowed = await _followRepository.IsFollowingAsync(currentUserId, profile.UserId);

                    profileHeaders.Add(new ProfileHeaderDto
                    {
                        Id = profile.UserId, // follow/unfollow üçün lazım olacaq
                        Username = user.UserName,
                        FullName = $"{profile.FirstName} {profile.LastName}",
                        ProfileImageUrl = profile.ProfileImageUrl,
                        CoverImageUrl = profile.CoverImageUrl,
                        FacebookUrl = profile.FacebookUrl,
                        TwitterUrl = profile.TwitterUrl,
                        InstagramUrl = profile.InstagramUrl,
                        YouTubeUrl = profile.YouTubeUrl,
                        IsFollowedByCurrentUser = isFollowed
                    });
                }
            }

            return new ResultDto<IEnumerable<ProfileHeaderDto>>
            {
                Data = profileHeaders,
                StatusCode = 200,
                IsSucced = true
            };
        }


        public async Task<ResultDto> UpdateProfileAsync(string userId, UpdateUserProfileDto dto)
        {
            var profile = await _userProfileRepository.GetByUserId(userId);

            if (profile is null)
                throw new NotFoundException("Profile not found");

            // Manual update (null check ilə — optional)
            if (!string.IsNullOrWhiteSpace(dto.FirstName))
                profile.FirstName = dto.FirstName;

            if (!string.IsNullOrWhiteSpace(dto.LastName))
                profile.LastName = dto.LastName;

            if (!string.IsNullOrWhiteSpace(dto.City))
                profile.City = dto.City;

            if (!string.IsNullOrWhiteSpace(dto.State))
                profile.State = dto.State;

            if (!string.IsNullOrWhiteSpace(dto.Country))
                profile.Country = dto.Country;

            if (!string.IsNullOrWhiteSpace(dto.Gender))
                profile.Gender = dto.Gender;

            if (dto.DateOfBirth.HasValue)
                profile.DateOfBirth = dto.DateOfBirth;

            if (!string.IsNullOrWhiteSpace(dto.MaritalStatus))
                profile.MaritalStatus = dto.MaritalStatus;

            if (!string.IsNullOrWhiteSpace(dto.Address))
                profile.Address = dto.Address;

            // Profile Image update
            if (dto.ProfileImage is { })
            {
                await _cloudinaryService.FileDeleteAsync(profile.ProfileImageUrl);

                var imagePath = await _cloudinaryService.FileUploadAsync(dto.ProfileImage);
                profile.ProfileImageUrl = imagePath;
            }

            // Cover Image update
            if (dto.CoverImage is { })
            {
                await _cloudinaryService.FileDeleteAsync(profile.CoverImageUrl);

                var imagePath = await _cloudinaryService.FileUploadAsync(dto.CoverImage);
                profile.CoverImageUrl = imagePath;
            }

            _userProfileRepository.Update(profile);
            await _userProfileRepository.SaveChangeAsync();

            return new ResultDto("Profile updated successfully", 200, true);
        }
    }
}
