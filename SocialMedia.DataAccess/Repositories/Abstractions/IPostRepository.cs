using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions.Generic;

namespace SocialMedia.DataAccess.Repositories.Abstractions
{
    public interface IPostRepository : IRepository<Post>
    {
        Task<Post?> GetPostById(Guid id);
        Task<IEnumerable<Post>> GetPostsByUserIdAsync(string userId);
        Task<IEnumerable<Post>> GetAllPostAsync();
        Task<IEnumerable<Post>> GetPostsByUsername(string username);
    }
}


