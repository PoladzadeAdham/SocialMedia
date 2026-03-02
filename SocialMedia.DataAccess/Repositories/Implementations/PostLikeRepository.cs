using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Context;
using SocialMedia.DataAccess.Repositories.Abstractions;
using SocialMedia.DataAccess.Repositories.Implementations.Generic;

namespace SocialMedia.DataAccess.Repositories.Implementations
{
    public class PostLikeRepository : Repository<PostLike>, IPostLikeRepository
    {
        private readonly AppDbContext _context;
        public PostLikeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<PostLike> GetLikeIncludingDeletedAsync(string userId, Guid postId)
        {
            return await _context.PostLikes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.PostId == postId);
        }

        public async Task<PostLike> GetLikeAsync(string userId, Guid postId)
        {
            return await _context.PostLikes
            .FirstOrDefaultAsync(x => x.UserId == userId && x.PostId == postId);
        }

        public async Task<IEnumerable<PostLike>> GetPostLikesAsync(Guid postId)
        {
            return await _context.PostLikes
            .Include(x => x.User)
                .ThenInclude(u => u.Profile)
            .Where(x => x.PostId == postId)
            .ToListAsync();
        }
    }
}
