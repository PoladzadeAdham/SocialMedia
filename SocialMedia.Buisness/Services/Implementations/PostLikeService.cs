using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.PostLikeDto;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class PostLikeService(IPostLikeRepository _postLikeRepository) : IPostLikeService
    {
        public async Task<ResultDto<int>> GetPostLikeCountAsync(Guid postId)
        {
            var likes = await _postLikeRepository.GetPostLikesAsync(postId);

            return new ResultDto<int>
            {
                Data = likes.Count(),
                StatusCode = 200,
                IsSucced = true,
            };
        }

        public async Task<ResultDto<IEnumerable<GetLikeDto>>> GetPostLikesAsync(Guid postId)
        {
            var likes = await _postLikeRepository.GetPostLikesAsync(postId);

            if (!likes.Any())
                return new ResultDto<IEnumerable<GetLikeDto>>
                {
                    Message = "Like tapilmadi",
                    StatusCode = 404,
                    IsSucced = false
                };

            var result = likes.Select(x => new GetLikeDto
            {
                UserId = x.UserId,
                Username = x.User.UserName,
                ProfileImageUrl = x.User.Profile?.ProfileImageUrl
            });

            return new ResultDto<IEnumerable<GetLikeDto>>
            {
                StatusCode = 200,
                Data = result,
                IsSucced = true
            };
        }

        public async Task<ResultDto> ToggleLikeAsync(Guid postId, string userId)
        {
            var existingLike = await _postLikeRepository
                        .GetLikeIncludingDeletedAsync(userId, postId); // important

            // varsa və silinməyibsə → unlike
            if (existingLike != null && !existingLike.IsDeleted)
            {
                existingLike.IsDeleted = true;
                await _postLikeRepository.SaveChangeAsync();

                return new ResultDto("Post unlike edildi", 200, true);
            }

            // varsa amma silinmişdisə → restore
            if (existingLike != null && existingLike.IsDeleted)
            {
                existingLike.IsDeleted = false;
                await _postLikeRepository.SaveChangeAsync();

                return new ResultDto("Post like edildi", 200, true);
            }

            // yoxdursa → yeni like
            var like = new PostLike
            {
                PostId = postId,
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
            };

            await _postLikeRepository.AddAsync(like);
            await _postLikeRepository.SaveChangeAsync();

            return new ResultDto("Post like edildi", 201, true);
        }
    }
}
