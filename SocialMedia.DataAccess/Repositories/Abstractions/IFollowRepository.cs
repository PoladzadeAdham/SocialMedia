using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions.Generic;

namespace SocialMedia.DataAccess.Repositories.Abstractions
{
    public interface IFollowRepository : IRepository<Follow>
    {
        Task<bool> IsFollowingAsync(string followerId, string followingId);
        Task<Follow> GetAsync(string followerId, string followingId);
        Task<int> GetFollowersCountAsync(string userId);
        Task<int> GetFollowingsCountAsync(string userId);

    }
}
