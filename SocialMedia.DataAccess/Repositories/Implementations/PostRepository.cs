using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Context;
using SocialMedia.DataAccess.Repositories.Abstractions;
using SocialMedia.DataAccess.Repositories.Implementations.Generic;

namespace SocialMedia.DataAccess.Repositories.Implementations
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        private readonly AppDbContext _context;
        public PostRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Post>> GetPostsByUsername(string username)
        {
            return await _context.Posts
                .Include(x => x.User)
                .ThenInclude(x => x.Profile)
                .Include(x => x.Comments)
                .ThenInclude(x => x.User)
                .ThenInclude(x=>x.Profile)
                .Include(x => x.Likes)
                .Where(x => x.User.UserName == username)
                .ToListAsync();
        }


        public async Task<Post?> GetPostById(Guid id)
        {
            return await _context.Posts
                           .Include(x => x.User)
                           .ThenInclude(x => x.Profile)
                           .Include(x => x.Comments)
                           .Include(x => x.Likes)
                           .FirstOrDefaultAsync(x => x.Id == id) ?? null;

        }

        public async Task<IEnumerable<Post>> GetPostsByUserIdAsync(string userId)
        {
            return await _context.Posts
                .Include(x => x.User)
                .ThenInclude(x => x.Profile)
                .Include(x => x.Comments)
                .ThenInclude(x=>x.User)
                .ThenInclude(x=>x.Profile)
                .Include(x => x.Likes)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetAllPostAsync()
        {
            return await _context.Posts.Include(x => x.User)
                                     .ThenInclude(x => x.Profile)
                                     .Include(x => x.Comments)
                                     .Include(x => x.Likes).ToListAsync();
        }

    }
}
