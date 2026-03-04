using SocialMedia.Buisness.Dtos;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IFollowService
    {
        Task<ResultDto> FollowAsync(string followerId, string followingId);
        Task<ResultDto> UnfollowAsync(string followerId, string followingId);
        Task<ResultDto<bool>> IsFollowingAsync(string followerId, string followingId);
    }
}
