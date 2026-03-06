using Microsoft.EntityFrameworkCore;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Exceptions;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class FollowService : IFollowService
    {
        private readonly IFollowRepository _followRepository;

        public FollowService(IFollowRepository followRepository)
        {
            _followRepository = followRepository;
        }

        public async Task<ResultDto> FollowAsync(string followerId, string followingId)
        {
            if (string.IsNullOrWhiteSpace(followerId) ||
        string.IsNullOrWhiteSpace(followingId))
                throw new Exception("Invalid user id.");

            if (followerId == followingId)
                throw new Exception("You cannot follow yourself.");

            var follow = new Follow
            {
                FollowerId = followerId,
                FollowingId = followingId
            };

            try
            {
                await _followRepository.AddAsync(follow);
                await _followRepository.SaveChangeAsync();
            }
            catch (DbUpdateException)
            {
                throw new Exception("Already following this user.");
            }

            return new ResultDto
            {
                StatusCode = 200,
                Message = "Follow edildi",
                IsSucced = true
            };

        }

        public async Task<ResultDto> UnfollowAsync(string followerId, string followingId)
        {
            if (string.IsNullOrWhiteSpace(followerId) ||
        string.IsNullOrWhiteSpace(followingId))
                throw new Exception("Invalid user id.");

            var follow = await _followRepository
                .GetAsync(followerId, followingId);

            if (follow == null)
                throw new NotFoundException("Follow not found.");

            follow.IsHardDeleted = true;
            _followRepository.Delete(follow);
            await _followRepository.SaveChangeAsync();

            return new ResultDto
            {
                StatusCode = 200,
                Message = "Unfollow edildi",
                IsSucced = true
            };
            
        }

        public async Task<ResultDto<bool>> IsFollowingAsync(string followerId, string followingId)
        {
            var result = await _followRepository
                .IsFollowingAsync(followerId, followingId);

            return new ResultDto<bool>
            {
                Data = result,
                StatusCode = 200,
                Message = result ? "Follow edilir." : "Follow edilmir.",
                IsSucced = true
            };
        }
    }
}
