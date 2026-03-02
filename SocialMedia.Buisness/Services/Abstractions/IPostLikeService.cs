using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.PostLikeDto;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IPostLikeService
    {
        Task<ResultDto> ToggleLikeAsync(Guid postId, string userId);

        Task<ResultDto<IEnumerable<GetLikeDto>>> GetPostLikesAsync(Guid postId);

        Task<ResultDto<int>> GetPostLikeCountAsync(Guid postId);
    }
}
