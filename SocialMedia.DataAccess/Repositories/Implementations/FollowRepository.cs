using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Context;
using SocialMedia.DataAccess.Repositories.Abstractions;
using SocialMedia.DataAccess.Repositories.Implementations.Generic;

namespace SocialMedia.DataAccess.Repositories.Implementations
{
    public class FollowRepository : Repository<Follow>, IFollowRepository
    {
        private readonly AppDbContext _context;
        public FollowRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsFollowingAsync(string followerId, string followingId)
        {
            return await _context.Follows
                .AnyAsync(x => x.FollowerId == followerId
                            && x.FollowingId == followingId);
        }

        public async Task<Follow> GetAsync(string followerId, string followingId)
        {
            return await _context.Follows
                .FirstOrDefaultAsync(x => x.FollowerId == followerId
                                       && x.FollowingId == followingId);
        }

        public async Task<int> GetFollowersCountAsync(string userId)
        {
            return await _context.Follows
                .CountAsync(x => x.FollowingId == userId);
        }

        public async Task<int> GetFollowingsCountAsync(string userId)
        {
            return await _context.Follows
                .CountAsync(x => x.FollowerId == userId);
        }

    }
}
