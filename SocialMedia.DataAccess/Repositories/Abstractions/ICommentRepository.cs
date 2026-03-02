using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions.Generic;

namespace SocialMedia.DataAccess.Repositories.Abstractions
{
    public interface ICommentRepository : IRepository<Comment>
    {
        Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(Guid postId);
    }
}
