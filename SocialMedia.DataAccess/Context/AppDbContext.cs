using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Interceptors;
using System.Reflection.Emit;

namespace SocialMedia.DataAccess.Context
{
    public class AppDbContext(BaseAuditableInterceptor _interceptor ,DbContextOptions options) : IdentityDbContext<AppUser, AppRole, string>(options)
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_interceptor);
            base.OnConfiguring(optionsBuilder);

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            builder.Entity<Post>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Comment>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<PostLike>().HasQueryFilter(x => !x.IsDeleted);
            base.OnModelCreating(builder);
        }


        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<Chat> Chats { get; set; }  
        public DbSet<AppUserChat> AppUserChats { get; set; }
        public DbSet<Message> Messages { get; set; }        

    }
}
