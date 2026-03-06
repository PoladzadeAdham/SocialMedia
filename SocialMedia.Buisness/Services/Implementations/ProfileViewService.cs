using Microsoft.AspNetCore.Identity;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class ProfileViewService : IProfileViewService
    {

        private readonly IUserProfileRepository _profileRepo;
        private readonly IPostRepository _postRepo;
        private readonly IFollowRepository _followRepo;
        private readonly UserManager<AppUser> _userManager;

        public ProfileViewService(
            IUserProfileRepository profileRepo,
            IPostRepository postRepo,
            IFollowRepository followRepo,
            UserManager<AppUser> userManager)
        {
            _profileRepo = profileRepo;
            _postRepo = postRepo;
            _followRepo = followRepo;
            _userManager = userManager;
        }


        public async Task<ResultDto<ProfileHeaderDto>> GetProfileHeaderByUsernameAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);

            if (user == null)
            {
                return new ResultDto<ProfileHeaderDto>
                {
                    StatusCode = 404,
                    IsSucced = false,
                    Message = "User not found"
                };
            }

            var profile = await _profileRepo.GetByUserId(user.Id);

            var postsCount = await _postRepo.CountAsync(x => x.UserId == user.Id);
            var followersCount = await _followRepo.CountAsync(x => x.FollowingId == user.Id);
            var followingCount = await _followRepo.CountAsync(x => x.FollowerId == user.Id);

            var result = new ProfileHeaderDto
            {
                FullName = user.Fullname,
                ProfileImageUrl = profile.ProfileImageUrl,
                CoverImageUrl = profile.CoverImageUrl,

                PostsCount = postsCount,
                FollowersCount = followersCount,
                FollowingCount = followingCount,

                FacebookUrl = profile.FacebookUrl,
                TwitterUrl = profile.TwitterUrl,
                InstagramUrl = profile.InstagramUrl,
                YouTubeUrl = profile.YouTubeUrl,
                Username = user.UserName,
            };

            return new ResultDto<ProfileHeaderDto>
            {
                Data = result,
                StatusCode = 200,
                IsSucced = true
            };
        }

        public async Task<ResultDto<ProfileHeaderDto>> 
            GetProfileHeaderAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var profile = await _profileRepo.GetByUserId(userId);

            var postsCount = await _postRepo.CountAsync(x => x.UserId == userId);
            var followersCount = await _followRepo.CountAsync(x => x.FollowingId == userId);
            var followingCount = await _followRepo.CountAsync(x => x.FollowerId == userId);

            var result = new ProfileHeaderDto
            {
                FullName = user.Fullname,
                ProfileImageUrl = profile.ProfileImageUrl,
                CoverImageUrl = profile.CoverImageUrl,

                PostsCount = postsCount,
                FollowersCount = followersCount,
                FollowingCount = followingCount,

                FacebookUrl = profile.FacebookUrl,
                TwitterUrl = profile.TwitterUrl,
                InstagramUrl = profile.InstagramUrl,
                YouTubeUrl = profile.YouTubeUrl
            };


            return new ResultDto<ProfileHeaderDto>
            {
                Data = result,
                StatusCode = 200,
                IsSucced = true,
            };

        }

    }
}
