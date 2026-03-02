using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions.Generic;

namespace SocialMedia.DataAccess.Repositories.Abstractions
{
    public interface IUserProfileRepository : IRepository<UserProfile>
    {
        Task<UserProfile> GetByUserId(string userId);
        Task<bool> ExistsAsync(string userId);

    }
}
