using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions.Generic;

namespace SocialMedia.DataAccess.Repositories.Abstractions
{
    public interface IPostLikeRepository : IRepository<PostLike>
    {
        Task<IEnumerable<PostLike>> GetPostLikesAsync(Guid postId);
        Task<PostLike> GetLikeAsync(string userId, Guid postId);
        Task<PostLike> GetLikeIncludingDeletedAsync(string userId, Guid postId);
    }
}
